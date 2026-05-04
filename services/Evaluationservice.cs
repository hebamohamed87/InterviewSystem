using InterviewManagementProject.Model;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace InterviewManagementProject.services
{
    public class Evaluationservice
    {
        private readonly InterviewContext _context;
        public Evaluationservice(InterviewContext context)
        {
            _context = context;
        }
        public void AddEvaluation(Evaluation evaluation)
        {
            var interview = _context.Interviews.FirstOrDefault(i => i.Id == evaluation.interviewid);
            if (interview == null)
                throw new Exception("interview not found ");

            if (interview.status.ToLower() !="completed")

                throw new Exception("Cannot evaluate before interview is completed");

            var AlreadyEvaluated = _context.Evaluations.Any(i => i.interviewid == evaluation.interviewid && i.interviewerid == evaluation.interviewerid);
            if (AlreadyEvaluated)

                throw new Exception("Interviewer already evaluated this interview");
            if (evaluation.Score < 1 || evaluation.Score > 10)
                throw new Exception("Score must be between 1 and 10");

            evaluation.ispassed = evaluation.Score > 7;
            _context.Evaluations.Add(evaluation);
            _context.SaveChanges();


        }
        public double GetCandidateAverage(int candidateId)
        {
            var scores = _context.Evaluations
                .Where(e => e.interview.CandidateId == candidateId)
                .Select(e => e.Score);

            if (!scores.Any())
                return 0;

            return scores.Average();
        }
    }
}
