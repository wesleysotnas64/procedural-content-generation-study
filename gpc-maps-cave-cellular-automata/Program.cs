using Raylib_cs;

int windowWidth = 800;
int windowHeight = 800;
int gridWidth = 200;
int gridHeight = 200;

int[,] grid = new int[gridWidth, gridHeight];
int seed = 42;
int neighbors = 4;
float wallProbability = 0.55f;

int cellSize = windowWidth / gridWidth;

InitGrid(grid);

Raylib.InitWindow(windowWidth, windowHeight, "Cave Generation Simulation");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        InitGrid(grid);
    }

    if (Raylib.IsKeyPressed(KeyboardKey.D))
    {
        CellularAutomataStep();
    }

    if (Raylib.IsKeyPressed(KeyboardKey.Q))
    {
        neighbors++;
        if (neighbors > 8) neighbors = 8;
    }

    if (Raylib.IsKeyPressed(KeyboardKey.A))
    {
        neighbors--;
        if (neighbors < 0) neighbors = 0;
    }

    if (Raylib.IsKeyPressed(KeyboardKey.W))
    {
        wallProbability += 0.05f;
        if (wallProbability > 1.0f) wallProbability = 1.0f;
    }

    if (Raylib.IsKeyPressed(KeyboardKey.S))
    {
        wallProbability -= 0.05f;
        if (wallProbability < 0.0f) wallProbability = 0.0f;
    }
    if (Raylib.IsKeyPressed(KeyboardKey.E))
    {
        seed++;
    }


    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.DarkGray);

    // for(int i = 0; i < gridWidth; i++) Raylib.DrawLine(i * cellSize, 0, i * cellSize, windowHeight, Color.DarkGray);
    // for(int i = 0; i < gridHeight; i++) Raylib.DrawLine(0, i * cellSize, windowWidth, i * cellSize, Color.DarkGray);
    
    RenderGrid();

    Raylib.DrawText($"Neighbors: {neighbors} | Wall Probability: {wallProbability:F2} | Seed: {seed}", 10, 10, 20, Color.Green);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

void InitGrid(int[,] grid)
{
    Random rand = new Random(seed);
    for (int line = 0; line < gridHeight; line++)
    {
        for (int column = 0; column < gridWidth; column++)
        {
            grid[line, column] = rand.NextDouble() < wallProbability ? 1 : 0; // 1: wall, 0: empty space
        }
    }
}

void RenderGrid()
{
    for (int line = 0; line < gridHeight; line++)
    {
        for (int column = 0; column < gridWidth; column++)
        {
            if (grid[line, column] == 1)
            {
                Raylib.DrawRectangle(column * cellSize, line * cellSize, cellSize, cellSize, Color.Black);
            }
        }
    }
}

void CellularAutomataStep()
{
    int[,] newGrid = new int[gridWidth, gridHeight];

    for (int line = 0; line < gridHeight; line++)
    {
        for (int column = 0; column < gridWidth; column++)
        {
            newGrid[column, line] = CountNeighbors(line, column);
        }
    }

    for(int line = 0; line < gridHeight; line++)
    {
        for (int column = 0; column < gridWidth; column++)
        {
            if (newGrid[line, column] < neighbors)
            {
                grid[column, line] = 0;
            }
            else if (newGrid[line, column] > neighbors)
            {
                grid[column, line] = 1;
            }
        }
    }
}

int CountNeighbors(int line, int column)
{
    int count = 0;

    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            if (x==0 && y==0) continue;
            int neighborX = column + x;
            int neighborY = line + y;
            
            if(neighborX >= 0 && neighborX < gridWidth && neighborY >= 0 && neighborY < gridHeight)
            {
                count += grid[neighborX, neighborY];
            }

        }
    }
    return count;
}
