using System;

namespace StudyHelperService
{
    public class StudyService : IStudyService
    {
        public double GetWeeklyStudyHours(int credits, double difficulty)
        {
            if (credits < 0 || difficulty <= 0)
                return 0.0;

            // 2 hr per credit multiply by diff
            return credits * 2.0 * difficulty;
        }
    }
}
