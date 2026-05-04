namespace InterviewManagementProject.Model
{
    public class Evaluation
    {
        public int id { get; set; }
        public double Score { get; set; }
        public string Feedback { get; set; }

       public bool ispassed { get; set; }
        public int interviewid {  get; set; }
        public Interview interview { get; set; }
        public int interviewerid {  get; set; }
        public Interviewer interviewer { get; set; }
    }
}
