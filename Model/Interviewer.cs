namespace InterviewManagementProject.Model
{
    public class Interviewer
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public ICollection<Interview> Interviews { get; set; }
    }
}
