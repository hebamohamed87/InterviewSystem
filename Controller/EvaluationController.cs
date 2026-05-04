using InterviewManagementProject.DTOS;
using InterviewManagementProject.Model;
using InterviewManagementProject.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterviewManagementProject.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EvaluationController : ControllerBase
    {
        private readonly Evaluationservice _service;
        private readonly InterviewContext _context;

        public EvaluationController(Evaluationservice service, InterviewContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpPost]
        public IActionResult Add(EvaluationDto dto)
        {
            var evaluation = new Evaluation
            {
                Score = dto.Score,
                Feedback = dto.Feedback,
                interviewid = dto.InterviewId,
                interviewerid = dto.InterviewerId
            };

            _service.AddEvaluation(evaluation);

            return Ok("Evaluation added successfully");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var evaluations = _context.Evaluations
                .Include(e => e.interview)
                .Include(e => e.interviewer)
                .ToList();

            return Ok(evaluations);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var evaluation = _context.Evaluations
                .Include(e => e.interview)
                .Include(e => e.interviewer)
                .FirstOrDefault(e => e.id == id);

            if (evaluation == null)
                return NotFound();

            return Ok(evaluation);
        }

        [HttpGet("candidate/{candidateId}")]
        public IActionResult GetByCandidate(int candidateId)
        {
            var evaluations = _context.Evaluations
                .Include(e => e.interview)
                .Where(e => e.interview.CandidateId == candidateId)
                .ToList();

            return Ok(evaluations);
        }
    }
}
