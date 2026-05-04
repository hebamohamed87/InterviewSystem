namespace InterviewManagementProject.Model
{
    public class Interview
    {
            public int Id { get; set; }
            public string TItle { get; set; }
            public DateTime ScheudeldAt { get; set; }
            public int CandidateId { get; set; }
            public Candidate Candidate { get; set; }

            public int InterviewerId { get; set; }
            public Interviewer Interviewer { get; set; }

        public string status { get; set; }
        public List<Evaluation> evaluations { get; set; } = new();


        }
    }


