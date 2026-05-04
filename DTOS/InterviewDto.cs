namespace InterviewManagementProject.DTOS
{
 
        public class InterviewDto
        {
            public string Title { get; set; }
            public string status { get; set; }
            public DateTime ScheudeldAt { get; set; }

        public int interviewerid { get; set; }
        public string interviewername { get; set; }
        public string candidatename { get; set; }
      
         public int candidateid { get; set; }
            
        }
    
}
