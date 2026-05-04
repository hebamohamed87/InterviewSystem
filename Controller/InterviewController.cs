using InterviewManagementProject.DTOS;
using InterviewManagementProject.Model;
using InterviewManagementProject.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterviewManagementProject.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewController : ControllerBase
    {
        private readonly Interviewservice _service;
        InterviewContext _context;

        public InterviewController(Interviewservice service, InterviewContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(InterviewDto dto)
        {
            var interview = new Interview
            {
                TItle = dto.Title,
                status = dto.status,
                ScheudeldAt = dto.ScheudeldAt,
              InterviewerId=dto.interviewerid,
               CandidateId=dto.candidateid,
               
              

            };

            _service.createinterview(interview);

            return Ok(interview);
        }
        [HttpGet]
        public IActionResult Getall()
        {
            var interviews = _context.Interviews.Include(i=>i.Interviewer).Include(i=>i.Candidate).
                Select(i=> new InterviewDto
                { Title=i.TItle,
                 ScheudeldAt=i.ScheudeldAt,
                 candidatename=i.Candidate.name,
                 interviewername=i.Interviewer.Name,
                 status=i.status,
                 candidateid=i.CandidateId,
                 interviewerid=i.InterviewerId


                }
                
                
                
                
                
                ).ToList();
            return Ok(interviews);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var interview = _context.Interviews.FirstOrDefault(i => i.Id == id);
            return Ok(interview);
        }

        [HttpPut("{id}")]
        public IActionResult update(InterviewDto dto, int id)
        {
            var interview = _context.Interviews.FirstOrDefault(i => i.Id == id);
            if (interview == null)
                return NotFound();
                interview.status = dto.status;
            interview.ScheudeldAt = dto.ScheudeldAt;
            interview.status = dto.status;
            _context.Interviews.Update(interview);
            _context.SaveChanges();
            return Ok(interview);
        }

    }
}
