using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace Romi.Match3System
{
    public class PuzzleManager : MonoBehaviour
    {
        public GameState state = GameState.IDLE;

        [SerializeField] TilePiece tilePrefabs;
        [SerializeField] GridTable gridTable;
        [SerializeField] LayerMask tileLayer;
        [SerializeField] float fallSpeed = 3f, switchDuration = 0.25f;
        [SerializeField] Ease easeType;
        [SerializeField] Transform mask;

        private List<GameObject> tileRef = new List<GameObject>();
        private TilePiece firstTile, secondTile;

        private bool[,] gridsOcc;
        private bool[,] gridsFilled;
        private TilePiece[,] tilesArray;
        public Vector3[,] gridsPos;

        private Camera cam;
        private MatchFinder matchFinder;

        //static fields
        public static event System.Action<MatchResult> OnMatchCollapsed;
        //raised whenever a tile moves, so a SoundManager can play the matching sound
        public static event System.Action<TileMoveType> OnTileMoved;

        private static int tableWidth, tableHeight;
        private bool _allowDrag;

        public static int TableWidth { get => tableWidth; }
        public static int TableHeight { get => tableHeight; }

        // Start is called before the first frame update
        void Start()
        {
            _allowDrag = true; 
            cam = Camera.main;
            matchFinder = new MatchFinder();
            matchFinder.Init();

            InitTiles();
            InitTables(gridTable.grids);
            FillGrid(gridTable.grids);
        }

        void InitTiles()
        {
            foreach (var item in gridTable.tiles)
            {
                TilePiece temp = Instantiate(tilePrefabs, Vector3.zero, Quaternion.identity);
                temp.TileSetup(item.tile, item.tile.name);
                tileRef.Add(temp.gameObject);
            }

            PoolingManager.Instance.ExternalSetup(tileRef, 15);

            for (var i = tileRef.Count - 1; i >= 0; i--)
            {
                Destroy(tileRef[i]);
            }
        }

        void InitTables(GridCol[] grids)
        {
            gridsOcc = new bool[grids.Length, grids[0].gridRow.Length];
            gridsFilled = new bool[grids.Length, grids[0].gridRow.Length];
            gridsPos = new Vector3[grids.Length, grids[0].gridRow.Length];
            tilesArray = new TilePiece[grids.Length, grids[0].gridRow.Length];

            tableWidth = grids.Length;
            tableHeight = grids[0].gridRow.Length;
        }

        void FillGrid(GridCol[] grids)
        {
            for (int i = 0; i < grids.Length; i++)
            {
                for (int j = 0; j < grids[i].gridRow.Length; j++)
                {
                    gridsOcc[i, j] = grids[i].gridRow[j].type == GridType.OCCUPIABLE;

                    int width = grids.Length;
                    int height = grids[i].gridRow.Length;
                    Vector3 pos = new Vector3(i - (width / 2f) + 0.5f, j - (height / 2f) + 0.5f, 0f);

                    gridsPos[i, j] = pos;

                    if (gridsOcc[i, j])
                    {
                        TilePiece tile = PoolingManager.Instance.UseObject(tileRef[Random.Range(0, tileRef.Count)], Vector3.zero, Quaternion.identity).GetComponent<TilePiece>();
                        //tile.transform.SetParent(PoolingManager.Instance.transform);
                        tile.transform.localPosition = pos;
                        tile.SetIndex(i, j);
                        tilesArray[i, j] = tile;
                        gridsFilled[i, j] = true;
                    }
                    else
                    {
                        tilesArray[i, j] = null;
                        gridsFilled[i, j] = false;
                    }
                }
            }

            mask.SetAsLastSibling();
            mask.localScale = new Vector3(TableWidth, TableHeight, 1f);

            this.DelayedRun(delegate { FindMatch(); }, 0.5f);
        }

        void ShuffleGrids()
        {
            OnTileMoved?.Invoke(TileMoveType.Shuffle);

            for (int x = 0; x < tableWidth; x++)
            {
                for (int y = 0; y < tableHeight; y++)
                {
                    if (gridsOcc[x, y])
                    {
                        PoolingManager.Instance.ReturnObject(tilesArray[x, y].gameObject);

                        TilePiece tile = PoolingManager.Instance.UseObject(tileRef[Random.Range(0, tileRef.Count)], Vector3.zero, Quaternion.identity).GetComponent<TilePiece>();
                        tile.SetIndex(x, y);
                        tile.transform.localPosition = gridsPos[x, y];
                        tilesArray[x, y] = tile;
                        gridsFilled[x, y] = true;
                    }
                }
            }

            FindMatch();
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
                OnDragStart(Input.mousePosition);

            if (Input.GetMouseButton(0))
                OnDrag(Input.mousePosition);

            if (Input.GetMouseButtonUp(0))
                OnDragEnd();
        }

        public void OnDragStart(Vector3 screenPos)
        {
            _allowDrag = true;

            if (state == GameState.ANIMATING)
                return; // ignore input while the board is resolving

            TilePiece tile = GetTileAt(screenPos);

            if (tile == null)
            {
                FlushSelection(); // pressed on empty space: clear the current selection
                return;
            }

            if (firstTile == null)
            {
                firstTile = tile; // start a new drag/selection on the pressed tile
                state = GameState.DRAGGING;
                return;
            }

            if (tile == firstTile)
                return; // re-pressing the selected tile keeps it selected

            if (AreNeighbors(firstTile, tile))
            {
                // clicked a direct neighbor of the already-selected tile: swap them
                secondTile = tile;
                _allowDrag = false;
                DoSwitch(firstTile, secondTile);
            }
            else
            {
                firstTile = tile; // move the selection to the newly pressed tile
                state = GameState.DRAGGING;
            }
        }

        public void OnDrag(Vector3 screenPos)
        {
            if (!_allowDrag && state != GameState.DRAGGING)
                return;
            if (firstTile == null)
                return;

            TilePiece tile = GetTileAt(screenPos);

            // While held, only a direct horizontal/vertical neighbor of the
            // pressed tile may trigger a swap. Dragging across any other tile
            // is ignored, so one drag can never re-select or move extra tiles.
            if (tile == null || tile == firstTile || !AreNeighbors(firstTile, tile))
                return;

            secondTile = tile;
            _allowDrag = false; // allow at most one swap per press
            DoSwitch(firstTile, secondTile);
        }

        public void OnDragEnd()
        {
            // Re-arm for the next press. If a swap was triggered this press,
            // the match/revert flow flushes the selection once it resolves;
            // otherwise the tile stays selected so a follow-up click on one
            // of its neighbors can still swap it.
            _allowDrag = true;
        }

        TilePiece GetTileAt(Vector3 screenPos)
        {
            Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 10f, tileLayer);

            return hit.collider != null ? hit.collider.GetComponent<TilePiece>() : null;
        }

        bool AreNeighbors(TilePiece a, TilePiece b)
        {
            // only direct horizontal/vertical neighbors, no diagonals
            return Mathf.Abs(a.X - b.X) + Mathf.Abs(a.Y - b.Y) == 1;
        }

        void DoSwitch(TilePiece first, TilePiece second)
        {
            state = GameState.ANIMATING;

            OnTileMoved?.Invoke(TileMoveType.Swap);

            var switchSeq = DOTween.Sequence();
            switchSeq.SetAutoKill(false);

            switchSeq.Insert(0f, first.transform.DOLocalMove(gridsPos[second.index.x, second.index.y], switchDuration));
            switchSeq.Insert(0f, second.transform.DOLocalMove(gridsPos[first.index.x, first.index.y], switchDuration));
            switchSeq.OnComplete(delegate 
            {
                CompletedSwitch(first, second, switchSeq);
            });
        }

        void CompletedSwitch(TilePiece first, TilePiece second, Sequence seq)
        {
            SwapResult(first, second);

            if (FindMatch())
            {
                seq.Kill();
            }
            else
            {
                RevertSwitch(first, second, seq);
            }
        }

        void RevertSwitch(TilePiece first, TilePiece second, Sequence seq)
        {
            OnTileMoved?.Invoke(TileMoveType.SwapRevert);

            seq.OnRewind(delegate 
            {
                SwapResult(first, second);
                FlushSelection();
                seq.Kill(); 
            });
            seq.PlayBackwards();
        }

        void ProcessResult(CombinationResult[] results)
        {
            foreach (CombinationResult result in results)
            {
                List<Vector3> tilesPos = new();

                foreach (TilePiece tile in result.foundTiles)
                {
                    tilesPos.Add(tile.transform.position);
                    tilesArray[tile.X, tile.Y] = null;
                    gridsFilled[tile.X, tile.Y] = false;

                    PoolingManager.Instance.ReturnObject(tile.gameObject);        
                }

                var matchResult = new MatchResult()
                {
                    CollapsedTileId = result.foundTiles[0].id,
                    CollapsedTileAmount = result.foundTiles.Count,
                    CollapsedPositions = tilesPos
                };

                LogExt.Log(matchResult.ToString());
                OnMatchCollapsed?.Invoke(matchResult);
            }
        }

        bool FindMatch()
        {
            state = GameState.ANIMATING;

            CombinationResult[] results = matchFinder.FindCombinations(tilesArray);

            if (results != null && results.Length > 0)
            {
                ProcessResult(results);
                CompressAndFill();
                return true;
            }
            else
            {
                FindPossibilites();
                return false;
            }
        }

        void FindPossibilites()
        {
            CombinationResult[] results = matchFinder.FindPossibilities(tilesArray);

            LogExt.Log("Match! Num Possibilities: " + results.Length);

            if (results != null && results.Length > 0)
            {
                FlushSelection();
            }
            else
            {
                this.DelayedRun(ShuffleGrids, 1f);
            }
        }

        void CompressAndFill()
        {
            Sequence fillSeq = DOTween.Sequence();
            fillSeq.OnComplete(() => FindMatch());

            int timeOffset = 0;

            //loop thru empty grid, and push the above tile down
            for (int y = 0; y < TableHeight; y++)
            {
                for (int x = 0; x < TableWidth; x++)
                {
                    if (!gridsFilled[x, y] && gridsOcc[x, y])
                    {
                        timeOffset++;

                        TilePiece currentTile = null;

                        Vector3 emptyPos = gridsPos[x, y];
                        Vector3 firstStop = emptyPos, secondStop = emptyPos, spawnPos = emptyPos;

                        for (int k = y; k < TableHeight; k++) // loop thru the column row upwards
                        {
                            float fallDuration = 1f;
                            float fillOffset = timeOffset / 10f;

                            LogExt.Log(fillOffset);

                            if (gridsOcc[x, k]) 
                            {
                                if (gridsFilled[x, k]) //if found tiles, move it down
                                {
                                    LogExt.Log("Move down :" + x + " , " + k);
                                    //grab the found tile
                                    currentTile = tilesArray[x, k];

                                    gridsFilled[x, k] = false;
                                    tilesArray[x, k] = null;
                                    currentTile.SetIndex(x, y);

                                    fallDuration = (k - y) / fallSpeed;
                                }
                                else if (!gridsFilled[x, k] && k == TableHeight - 1) // if no tiles found up to the most top row, spawn new one
                                {
                                    LogExt.Log("Spawning :" + x + " , " + k);

                                    fallDuration = (TableHeight - y) / fallSpeed;
                                    spawnPos = emptyPos.OverrideY(gridsPos[x, k].y + 1);

                                    currentTile = PoolingManager.Instance.UseObject(tileRef[Random.Range(0, tileRef.Count)], Vector3.zero, Quaternion.identity).GetComponent<TilePiece>();
                                    currentTile.transform.localPosition = spawnPos;
                                    currentTile.SetIndex(x, y);
                                }
                                else if (!gridsFilled[x, k]) //not found, skip 1 iteration
                                {
                                    continue;
                                }

                                LogExt.Log(string.Format("y: {0} , k: {1}, fallDuration: {2}", y, k, fallDuration));

                                OnTileMoved?.Invoke(TileMoveType.Fall);

                                fillSeq.Insert(fillOffset, currentTile.transform.DOLocalMove(emptyPos, fallDuration).SetEase(easeType));

                                tilesArray[x, y] = currentTile;
                                gridsFilled[x, y] = true;
                                break;
                            }
                            else if (!gridsOcc[x, k]) 
                            {
                                OnTileMoved?.Invoke(TileMoveType.Collapse);

                                Sequence slideSeq = DOTween.Sequence();

                                int leftSide = Mathf.Clamp(x - 1, 0, x);
                                int rightSide = Mathf.Clamp(x + 1, x, TableWidth - 1);
                                int pickedSide = x;

                                //check neighbor grid have unoccupiable space or not
                                if (gridsOcc[leftSide, k] && leftSide < x)
                                {
                                    firstStop = gridsPos[leftSide, k];
                                    secondStop = gridsPos[x, k - 1];
                                    pickedSide = leftSide;
                                }
                                else if (gridsOcc[rightSide, k] && rightSide > x)
                                {
                                    firstStop = gridsPos[rightSide, k];
                                    secondStop = gridsPos[x, k - 1];
                                    pickedSide = rightSide;
                                }

                                currentTile = tilesArray[pickedSide, k];
                                fallDuration = (k - y) / fallSpeed;

                                if (currentTile == null)
                                {
                                    fallDuration = (TableHeight - y) / fallSpeed;

                                    currentTile = CompressColumn(pickedSide, k);
                                }

                                gridsFilled[pickedSide, k] = false;
                                tilesArray[pickedSide, k] = null;
                                currentTile.SetIndex(x, y);

                                slideSeq.Append(currentTile.transform.DOLocalMove(firstStop, fallDuration / 3f).SetEase(easeType));
                                slideSeq.Append(currentTile.transform.DOLocalMove(secondStop, fallDuration / 3f).SetEase(easeType));
                                slideSeq.Append(currentTile.transform.DOLocalMove(emptyPos, fallDuration / 3f).SetEase(easeType));

                                timeOffset += 2;
                                fillOffset = timeOffset / 10f;

                                fillSeq.Insert(fillOffset, slideSeq);

                                tilesArray[x, y] = currentTile;
                                gridsFilled[x, y] = true;

                                break;
                            }
                        }
                    }
                }
            }
        }

        TilePiece CompressColumn(int x, int y)
        {
            TilePiece tile = null;

            for (int k = y; k < TableHeight; k++)
            {
                if (tilesArray[x, k] != null)
                {
                    tile = tilesArray[x, k];

                    tile.SetIndex(x, y);
                    gridsFilled[x, k] = false;
                    tilesArray[x, k] = null;
                    break;
                }
                else if (tilesArray[x, k] == null && k == TableHeight - 1)
                {
                    tile = PoolingManager.Instance.UseObject(tileRef[Random.Range(0, tileRef.Count)], Vector3.zero, Quaternion.identity).GetComponent<TilePiece>();
                    tile.transform.localPosition = gridsPos[x, k].OverrideY(gridsPos[x, k].y + 1f);
                    break;
                }
            }

            return tile;
        }

        void SwapResult(TilePiece first, TilePiece second)
        {
            Vector2Int swap = second.index;

            second.index = first.index;
            first.index = swap;

            //grab first tile, cache to temp var
            TilePiece tmp = tilesArray[first.X, first.Y];

            //assign second tile to the first one
            tilesArray[first.X, first.Y] = tilesArray[second.X, second.Y];

            //assign first tile to be the second
            tilesArray[second.X, second.Y] = tmp;
        }

        void FlushSelection()
        {
            firstTile = secondTile = null;
            state = GameState.IDLE;
        }

        float GetTime(float distance, float speed)
        {
            return distance / speed;
        }
    }
}
