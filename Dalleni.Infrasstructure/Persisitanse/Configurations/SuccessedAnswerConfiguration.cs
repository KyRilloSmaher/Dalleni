using Dalleni.Domin.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalleni.Infrastructure.Persisitanse.Configurations
{
    public class SuccessedAnswerConfiguration
        : IEntityTypeConfiguration<SuccessedAnswer>
    {
        public void Configure(EntityTypeBuilder<SuccessedAnswer> builder)
        {
            builder.ToTable("SuccessedAnswers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.AnswerId)
                .IsRequired();

            builder.Property(x => x.IsSuccessed)
                .IsRequired();

            // User -> SuccessedAnswers
            builder.HasOne(x => x.User)
                .WithMany(user => user.SuccessedAnswers)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Answer -> SuccessedAnswers
            builder.HasOne(x => x.Answer)
                .WithMany(answer => answer.SuccessedAnswers)
                .HasForeignKey(x => x.AnswerId)
                .OnDelete(DeleteBehavior.Restrict);

            // One record per user per answer
            builder.HasIndex(x => new
            {
                x.UserId,
                x.AnswerId
            })
            .IsUnique();
        }
    }
}