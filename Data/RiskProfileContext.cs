using Microsoft.EntityFrameworkCore;
using RiskProfileBackend.Models;

namespace RiskProfileBackend.Data
{
    public class RiskProfilerContext : DbContext
    {
        public RiskProfilerContext(DbContextOptions<RiskProfilerContext> options) : base(options) { }

        public DbSet<Question> Questions { get; set; }
        public DbSet<AnswerOption> AnswerOptions { get; set; }
        public DbSet<UserResponse> UserResponses { get; set; }
        public DbSet<RiskProfileResult> RiskProfileResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed all 12 questions
            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, Text = "If the performance of an investment you have recently made is below your expectations or in negative, how would you feel?" },
                new Question { Id = 2, Text = "When you invest your money in any instrument, what thought comes to your mind first?" },
                new Question { Id = 3, Text = "After you have made an investment, how do you usually feel?" },
                new Question { Id = 4, Text = "If you had to make an investment decision without consulting or discussing it with anybody, how would you feel?" },
                new Question { Id = 5, Text = "Experts tell you that investments are subject to risk and you have to be prepared for losses as well as gains. What is the level of loss in your investment that you are willing to accept?" },
                new Question { Id = 6, Text = "Equity assets can counter the eroding effect of inflation but is risky in short-term." },
                new Question { Id = 7, Text = "How familiar are you with the share markets and stocks?" },
                new Question { Id = 8, Text = "What do you normally associate the word 'Risk' with?" },
                new Question { Id = 9, Text = "Which of the risk/return scenarios would you be most comfortable with?" },
                new Question { Id = 10, Text = "What's Your Age Bracket?" },
                new Question { Id = 11, Text = "What's your Investment Experience in Capital Markets / Stocks / Equity Mutual Funds?" },
                new Question { Id = 12, Text = "What's your typical Investment Time Horizon?" }
            );

            
            modelBuilder.Entity<AnswerOption>().HasData(
                //Q1
                new AnswerOption { Id = 1, QuestionId = 1, Text = "Very upset", Score = 10 },
                new AnswerOption { Id = 2, QuestionId = 1, Text = "Somewhat upset, but hope that it will improve in the future", Score = 20 },
                new AnswerOption { Id = 3, QuestionId = 1, Text = "Uneasy but willing to take it in my stride", Score = 30 },
                new AnswerOption { Id = 4, QuestionId = 1, Text = "Not upset because I know that all investments carry risk", Score = 40 },

                //Q2
                new AnswerOption { Id = 5, QuestionId = 2, Text = "I should not lose my money", Score = 10 },
                new AnswerOption { Id = 6, QuestionId = 2, Text = "This should not turn out to be a bad investment", Score = 20 },
                new AnswerOption { Id = 7, QuestionId = 2, Text = "This should turn out to be a good investment", Score = 30 },
                new AnswerOption { Id = 8, QuestionId = 2, Text = "I know this is a good decision", Score = 40 },

                // Q3
                new AnswerOption { Id = 9, QuestionId = 3, Text = "Very worried", Score = 10 },
                new AnswerOption { Id = 10, QuestionId = 3, Text = "Somewhat worried", Score = 20 },
                new AnswerOption { Id = 11, QuestionId = 3, Text = "Somewhat satisfied", Score = 30 },
                new AnswerOption { Id = 12, QuestionId = 3, Text = "Very satisfied", Score = 40 },

                // Q4
                new AnswerOption { Id = 13, QuestionId = 4, Text = "Very unsure", Score = 10 },
                new AnswerOption { Id = 14, QuestionId = 4, Text = "Not very confident", Score = 20 },
                new AnswerOption { Id = 15, QuestionId = 4, Text = "Some what confident", Score = 30 },
                new AnswerOption { Id = 16, QuestionId = 4, Text = "Very confident", Score = 40 },

                // Q5
                new AnswerOption { Id = 17, QuestionId = 5, Text = "I would hate to see any kind of loss in my investments", Score = 10 },
                new AnswerOption { Id = 18, QuestionId = 5, Text = "I will be willing to take up to a 20% loss", Score = 20 },
                new AnswerOption { Id = 19, QuestionId = 5, Text = "I can perhaps bear a loss of up to 40%", Score = 30 },
                new AnswerOption { Id = 20, QuestionId = 5, Text = "I am willing to take any kind of loss", Score = 40 },

                // Q6
                new AnswerOption { Id = 21, QuestionId = 6, Text = "I don't know what inflation is", Score = 10 },
                new AnswerOption { Id = 22, QuestionId = 6, Text = "Inflation may erode my savings but I have no tolerance for loss.", Score = 20 },
                new AnswerOption { Id = 23, QuestionId = 6, Text = "I am conscious of the risks inflation presents, but would prefer a middle ground.", Score = 30 },
                new AnswerOption { Id = 24, QuestionId = 6, Text = "I am comfortable with this trade off to beat inflation.", Score = 40 },

                // Q7
                new AnswerOption { Id = 25, QuestionId = 7, Text = "Very little understanding or interest.", Score = 10 },
                new AnswerOption { Id = 26, QuestionId = 7, Text = "Have enough experience to understand the importance of diversification.", Score = 20 },
                new AnswerOption { Id = 27, QuestionId = 7, Text = "Know that markets fluctuate & different assets have different risk-return profile", Score = 30 },
                new AnswerOption { Id = 28, QuestionId = 7, Text = "Understand all investment sectors & know various factors influencing performance.", Score = 40 },

                // Q8
                new AnswerOption { Id = 29, QuestionId = 8, Text = "Danger", Score = 10 },
                new AnswerOption { Id = 30, QuestionId = 8, Text = "Uncertainty", Score = 20 },
                new AnswerOption { Id = 31, QuestionId = 8, Text = "Opportunity", Score = 30 },
                new AnswerOption { Id = 32, QuestionId = 8, Text = "Thrill", Score = 40 },

                // Q9
                new AnswerOption { Id = 33, QuestionId = 9, Text = "Low risk/return (maximum return 6% pa, minimum return 0% pa)", Score = 10 },
                new AnswerOption { Id = 34, QuestionId = 9, Text = "Moderate risk/return (maximum return 9% pa, minimum return -5% pa)", Score = 20 },
                new AnswerOption { Id = 35, QuestionId = 9, Text = "Above average risk/return (maximum return 12% pa, minimum return -10% pa)", Score = 30 },
                new AnswerOption { Id = 36, QuestionId = 9, Text = "High risk/return (maximum return 15% pa, minimum return -20% pa)", Score = 40 },

                // Q10
                new AnswerOption { Id = 37, QuestionId = 10, Text = "More than 60", Score = 10 },
                new AnswerOption { Id = 38, QuestionId = 10, Text = "45 to 60", Score = 20 },
                new AnswerOption { Id = 39, QuestionId = 10, Text = "35 to 45", Score = 30 },
                new AnswerOption { Id = 40, QuestionId = 10, Text = "Less than 35", Score = 40 },

                // Q11
                new AnswerOption { Id = 41, QuestionId = 11, Text = "Less than 1 Year", Score = 10 },
                new AnswerOption { Id = 42, QuestionId = 11, Text = "1 to 3 Years", Score = 20 },
                new AnswerOption { Id = 43, QuestionId = 11, Text = "3 to 7 Years", Score = 30 },
                new AnswerOption { Id = 44, QuestionId = 11, Text = "More than 7 years", Score = 40 },

                // Q12
                new AnswerOption { Id = 45, QuestionId = 12, Text = "Less than 1 Year", Score = 10 },
                new AnswerOption { Id = 46, QuestionId = 12, Text = "1 to 3 Years", Score = 20 },
                new AnswerOption { Id = 47, QuestionId = 12, Text = "3 to 7 Years", Score = 30 },
                new AnswerOption { Id = 48, QuestionId = 12, Text = "More than 7 years", Score = 40 }


            );
            base.OnModelCreating(modelBuilder);
        }
    }
}
