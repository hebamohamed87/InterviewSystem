using InterviewManagementProject.DTOS;
using InterviewManagementProject.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace InterviewManagementProject.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewerController : ControllerBase
    {
            InterviewContext _context;
            public InterviewerController(InterviewContext context)
            {
                _context = context;
            }
            [HttpPost]
            public IActionResult add(Interviewerdto dto)
            {
                var interviewer = new Interviewer
                {
                    Name = dto.name,
                    Department = dto.department,
                    JobTitle = dto.jobtitle

                };
                _context.Interviewers.Add(interviewer);
                _context.SaveChanges();
                return Ok(interviewer);

            }
            [HttpDelete("{id}")]
            public IActionResult delete(int id)
            {
                var interviwer = _context.Interviewers.FirstOrDefault(x => x.Id == id);
            if (interviwer == null)
                return NotFound();
                    _context.Interviewers.Remove(interviwer);
                _context.SaveChanges();
                return Ok("deleted");
            }
        }
}
