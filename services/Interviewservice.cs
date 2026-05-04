using InterviewManagementProject.Model;

namespace InterviewManagementProject.services
{
    public class Interviewservice
    {
        InterviewContext _context;
        public Interviewservice(InterviewContext context) 
        { _context = context;
            
        }
        public void createinterview (Interview interview)
        {
            var conflict = _context.Interviews.Any(i =>
      i.InterviewerId == interview.InterviewerId &&
      i.ScheudeldAt == interview.ScheudeldAt &&
      i.Id != interview.Id
  );
            if (conflict)
            {
               throw new Exception("Time confilcts");
            }
            _context.Interviews.Add(interview);
            _context.SaveChanges(); 
        }
    }
}
