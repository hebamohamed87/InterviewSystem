namespace InterviewManagementProject.DTOS
{
    public class EvaluationDto
    {
        public double Score { get; set; }
        public string Feedback { get; set; }

        public int InterviewId { get; set; }
        public int InterviewerId { get; set; }
    }
}
