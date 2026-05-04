using Microsoft.EntityFrameworkCore;

namespace InterviewManagementProject.Model
{
    public class InterviewContext:DbContext
    {
        public InterviewContext(DbContextOptions<InterviewContext> options) : base(options) { }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<Interviewer> Interviewers { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Interview>()
               .HasOne(i => i.Candidate)
               .WithMany(c => c.Interviews)
               .HasForeignKey(i => i.CandidateId)
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Interview>()
                .HasOne(i => i.Interviewer)
                .WithMany(x => x.Interviews)
                .HasForeignKey(i => i.InterviewerId)
                .OnDelete(DeleteBehavior.NoAction);  

            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.interview)
                .WithMany(i => i.evaluations)
                .HasForeignKey(e => e.interviewid)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.interviewer)
                .WithMany()
                .HasForeignKey(e => e.interviewerid)
                .OnDelete(DeleteBehavior.NoAction);

      
    }

     

    }
}
