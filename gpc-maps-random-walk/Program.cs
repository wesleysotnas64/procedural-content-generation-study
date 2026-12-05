using Raylib_cs;

int windowWidth = 800;
int windowHeight = 800;
int gridWidth = 200;
int gridHeight = 200;

int[,] grid = new int[gridWidth, gridHeight];
int seed = 42;
int steps = 10000;
float inertia = 0.7f;

int cellSize = windowWidth / gridWidth;

InitGrid(grid);

Raylib.InitWindow(windowWidth, windowHeight, "Random Walk Simulation");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        InitGrid(grid);
        RandomWalk(seed, grid, steps, inertia);
    }

    if (Raylib.IsKeyPressed(KeyboardKey.S))
    {
        seed++;
        InitGrid(grid);
        RandomWalk(seed, grid, steps, inertia);
    }

    if (Raylib.IsKeyPressed(KeyboardKey.I))
    {
        inertia += 0.1f;
        if (inertia > 1.0f) inertia = 1.0f;
    }
    if (Raylib.IsKeyPressed(KeyboardKey.K))
    {
        inertia -= 0.1f;
        if (inertia < 0.0f) inertia = 0.0f;
    }


    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    for(int i = 0; i < gridWidth; i++) Raylib.DrawLine(i * cellSize, 0, i * cellSize, windowHeight, Color.DarkGray);
    for(int i = 0; i < gridHeight; i++) Raylib.DrawLine(0, i * cellSize, windowWidth, i * cellSize, Color.DarkGray);
    

    for (int x = 0; x < gridWidth; x++)
    {
        for (int y = 0; y < gridHeight; y++)
        {
            if (grid[x, y] == 1)
            {
                Raylib.DrawRectangle(x * cellSize, y * cellSize, cellSize, cellSize, Color.Gray);
            }
        }
    }

    Raylib.DrawText($"Seed: {seed} | Inertia: {inertia:F1}", 10, 10, 20, Color.Green);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

static void RandomWalk(int seed, int[,] grid, int steps, float inertia)
{
    int gridWidth = grid.GetLength(0);
    int gridHeight = grid.GetLength(1);

    int agentPositionX = gridWidth / 2;
    int agentPositionY = gridHeight / 2;

    Random random = new(seed);
    int direction;
    int lastDirection = random.Next(4); // 0: up, 1: right, 2: down, 3: left

    for (int i = 0; i < steps; i++)
    {
        direction = lastDirection switch
        {
            // up
            0 => random.NextDouble() < inertia ? 0 : random.Next(4),
            // right
            1 => random.NextDouble() < inertia ? 1 : random.Next(4),
            // down
            2 => random.NextDouble() < inertia ? 2 : random.Next(4),
            // left
            3 => random.NextDouble() < inertia ? 3 : random.Next(4),
            _ => random.Next(4),
        };

        lastDirection = direction;

        if (direction == 0 && agentPositionY > 0) agentPositionY--;
        else if (direction == 1 && agentPositionX < gridWidth - 1) agentPositionX++;
        else if (direction == 2 && agentPositionY < gridHeight - 1) agentPositionY++;
        else if (direction == 3 && agentPositionX > 0) agentPositionX--;

        grid[agentPositionX, agentPositionY] = 1;
    }
}


void InitGrid(int[,] grid)
{
    for (int x = 0; x < gridWidth; x++)
    {
        for (int y = 0; y < gridHeight; y++)
        {
            grid[x, y] = 0;
        }
    }
}