using BadApple;

internal class Program
{
    private static async Task Main(string[] args)
    {
        string videoName = "bad-apple.mp4";
        string outputDirectoy = "frames";
        string outputPath = Path.Combine(AppContext.BaseDirectory, outputDirectoy);
        string debugFrames = Path.Combine(AppContext.BaseDirectory, "DebugFrames");
        double fps = 10;

        // Get the fps from the console
        Console.WriteLine("Target FPS:");
        bool validFps = false;
        do
        {
            string consoleFps = Console.ReadLine();
            if (double.TryParse(consoleFps, out fps))
            {
                validFps = true;
            }
            else
            {
                Console.WriteLine("Please enter a number only");
            }
        }
        while (!validFps);

        await VideoFrameExtractor.ExtractFrames(
            Path.Combine(AppContext.BaseDirectory, videoName),
            outputPath,
            fps,
            true);
        FrameProcessor.Frame[] frames = await FrameProcessor.LoadFrames(outputPath, fps);
    }
}