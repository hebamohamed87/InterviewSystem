using InterviewManagementProject.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InterviewManagementProject.services;
using InterviewManagementProject.DTOS;
namespace InterviewManagementProject.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        readonly InterviewContext _Context;

        public CandidateController(InterviewContext context)
        {
            _Context = context;
        }


        [HttpPost]
        public IActionResult Add(Candidatedto dto)
        {
            var candidate = new Candidate
            {
                name = dto.name,
                address = dto.address,
                age = dto.age,
                JobAppliedFor = dto.JobAppliedFor,
                Major = dto.Major,
                YearsOfExperience = dto.YearsOfExperience
            };
            _Context.Candidates.Add(candidate);
            _Context.SaveChanges();
            return Ok(candidate);
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var candidates = _Context.Candidates
                .Select(c => new
                {
                    c.id,
                    c.name,
                    Interviews = c.Interviews.Select(i => new
                    {
                        i.Id,
                        i.TItle,
                        i.ScheudeldAt,
                        Evaluations = i.evaluations.Select(e => new
                        {
                            e.id,
                            e.Score,
                            e.ispassed
                        })
                    })
                })
                .ToList();

            return Ok(candidates);
        }
        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            var candidate = _Context.Candidates.FirstOrDefault(i => i.id == id);
            if (candidate == null)
                return NotFound();
            _Context.Candidates.Remove(candidate);
            _Context.SaveChanges();

            return Ok("deleted");

        }
        [HttpPut("{id}")]
        public IActionResult update(Candidatedto dto, int id)
        {
           

            var candidate = _Context.Candidates.Where(i => i.id == id).FirstOrDefault();
            if (candidate == null)
                return NotFound();
            candidate.name = dto.name;
            candidate.address = dto.address;
            candidate.age = dto.age;
            candidate.JobAppliedFor = dto.JobAppliedFor;


            _Context.Candidates.Update(candidate);
            _Context.SaveChanges(true);
            return Ok(candidate);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var candidate = _Context.Candidates
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.evaluations)
                .FirstOrDefault(c => c.id == id);

            if (candidate == null)
                return NotFound();

            return Ok(candidate);
        }
    }
}
