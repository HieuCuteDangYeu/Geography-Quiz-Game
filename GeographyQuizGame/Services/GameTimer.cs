using System.Diagnostics;

namespace GeographyQuizGame.Services
{
    public class GameTimer
    {
        private readonly Stopwatch stopwatch;

        public GameTimer()
        {
            stopwatch = new Stopwatch();
        }

        public void StartTimer()
        {
            stopwatch.Restart();
        }

        public void StopTimer()
        {
            stopwatch.Stop();
        }

        public double GetElapsedTimeInMinutes()
        {
            return stopwatch.Elapsed.TotalMinutes;
        }
    }
}
