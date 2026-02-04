using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishCourse.Identity.Configuration
{
    public class RoleGonfiguration:IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
            new IdentityRole
                 {
                     Id = "1",
                     Name = "Visitor",
                     NormalizedName = "VISITOR",
                     ConcurrencyStamp = "1"
            },
            new IdentityRole
                  {    Id = "2",
                      Name = "Student",
                      NormalizedName = "STUDENT",
                      ConcurrencyStamp = "2"

                  },
            new IdentityRole
                   {
                       Id = "3",
                       Name = "Teacher",
                       NormalizedName = "TEACHER",
                       ConcurrencyStamp = "3"
                   },
            new IdentityRole
                    {   Id="4",
                        Name = "Administrator",
                        NormalizedName = "ADMINISTRATOR",
                        ConcurrencyStamp = "4"
                    },
            new IdentityRole
                     {
                         Id = "5",
                         Name = "Accountant",
                         NormalizedName = "ACCOUNTANT",
                         ConcurrencyStamp = "5"
                     },
            new IdentityRole
                {
                Id = "6",
                Name="Manager",
                NormalizedName="MANAGER",
                ConcurrencyStamp = "6"
                }
                );
        }
    }
}
