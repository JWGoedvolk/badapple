using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Text;

namespace BadApple
{
    public class FrameProcessor
    {
        const int BLOCKWIDTH = 8;
        const int BLOCKHEIGTH = 16;
        const string ramp = "@%#*+=-:. ";

        public sealed record Frame(string FileName, string[] AsciiLines);

        /// <summary>
        /// Loads all the frames in the output directory and loops through each and processes them
        /// </summary>
        /// <param name="frameDirectory"></param>
        /// <exception cref="DirectoryNotFoundException"></exception>
        public static async Task<Frame[]> LoadFrames(string frameDirectory, double targetFps)
        {
            bool isFirst = true;

            TimeSpan frameDuration = TimeSpan.FromSeconds(1.0 / targetFps);
            var processTimer = Stopwatch.StartNew();
            // Make sure we were given a vaild directory to go through
            if (!Directory.Exists(frameDirectory))
            {
                throw new DirectoryNotFoundException($"Given frames directory does not exist {frameDirectory}");
            }

            // Get all the frames in the directory
            string[] frameNames = Directory.GetFiles(frameDirectory);
            Frame[] asciiFrames = new Frame[frameNames.Length];
            //Console.WriteLine($"Found {frameNames.Length} frames to load");
            for (int i = 0; i < frameNames.Length; i++)
            {
                var frameTimer = Stopwatch.StartNew();
                using Bitmap frame = new Bitmap(frameNames[i]);
                string[] asciiLines = ProcessFrame(frame);
                asciiFrames[i] = new Frame(frameNames[i], asciiLines);

                if (isFirst)
                {
                    int columns = asciiFrames[0].AsciiLines.Max(line => line.Length);
                    int rows = asciiFrames[0].AsciiLines.Length;

                    int targetWidth = Math.Max(columns, Console.WindowWidth);
                    int targetHeight = Math.Max(rows, Console.WindowHeight);

                    Console.SetBufferSize(targetWidth, targetHeight);
                    Console.SetWindowSize(columns, rows);
                    Console.SetBufferSize(columns, rows);

                    isFirst = false;
                }
                //Console.Clear();
                Console.SetCursorPosition(0, 0);
                foreach (string line in asciiLines)
                {
                    Console.WriteLine(line);
                }
                Console.WriteLine($"Elapsed time: {processTimer.Elapsed.ToString()}");
                Console.WriteLine($"Frame time:   {frameTimer.Elapsed.ToString()}/{frameDuration}");
                Console.WriteLine($"Frame: {i}/{frameNames.Length}");
                TimeSpan remaining = frameDuration - frameTimer.Elapsed;
                if (remaining > TimeSpan.Zero)
                {
                    await Task.Delay(remaining);
                }
            }
            return asciiFrames;
        }

        public static string[] ProcessFrame(Bitmap frame)
        {
            if (frame == null)
            {
                throw new ArgumentNullException(nameof(frame));
            }

            int columns = (frame.Width + BLOCKWIDTH - 1) / BLOCKWIDTH;
            int rows = (frame.Height + BLOCKHEIGTH - 1) / BLOCKHEIGTH;
            string[] asciiLines = new string[rows];

            for (int blockY = 0, row = 0; blockY < frame.Height; blockY += BLOCKHEIGTH, row++)
            {
                string asciiLine = "";

                for (int blockX = 0; blockX < frame.Width; blockX += BLOCKWIDTH)
                {
                    int endY = Math.Min(blockY + BLOCKHEIGTH, frame.Height);
                    int endX = Math.Min(blockX + BLOCKWIDTH, frame.Width);
                    float brightness = 0;
                    int pixelCount = 0;

                    for (int pixelY = blockY; pixelY < endY; pixelY++)
                    {
                        for (int pixelX = blockX; pixelX < endX; pixelX++)
                        {
                            brightness += frame.GetPixel(pixelX, pixelY).GetBrightness();
                            pixelCount++;
                        }
                    }

                    brightness /= pixelCount;
                    int index = (int)Math.Round(brightness * (ramp.Length - 1));
                    asciiLine += ramp[index];
                }

                asciiLines[row] = asciiLine;
            }

            return asciiLines;
        }
    }
}
