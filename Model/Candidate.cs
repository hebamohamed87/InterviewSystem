namespace InterviewManagementProject.Model
{
    public class Candidate
    {

        public int id { get; set; }
        public string name { get; set; }
        public string Major { get; set; }
        public int age { get; set; }
        public string address { get; set; }
        public int YearsOfExperience { get; set; }
        public string JobAppliedFor { get; set; }
        public List<Interview> Interviews { get; set; }
        public List<Evaluation> evaluations { get; set; }

    }
}
