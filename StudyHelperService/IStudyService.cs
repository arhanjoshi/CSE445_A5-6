using System.ServiceModel;

namespace StudyHelperService
{
    [ServiceContract]
    public interface IStudyService
    {
        [OperationContract]
        double GetWeeklyStudyHours(int credits, double difficulty);
    }
}
