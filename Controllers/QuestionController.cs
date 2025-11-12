using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiskProfileBackend.Data;
using RiskProfileBackend.Models;



[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase { 
    private readonly RiskProfilerContext _context;
    public QuestionsController(RiskProfilerContext context) { 
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetQuestions()
    {
        try
        {
            var questions = await _context.Questions
                               .Include(q => q.Options)
                               .ToListAsync();
            return Ok(questions);
        }
        catch (Exception ex) { 
            return BadRequest(ex.Message);
        }

    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitResponses([FromBody] List<UserResponse> responses)
    {
        if (responses == null || responses.Count == 0)
            return BadRequest("No responses submitted.");

        
        int totalScore = 0;
        foreach (var response in responses)
        {
            var option =  _context.AnswerOptions.Where(p => p.Id == response.SelectedOptionId).FirstOrDefault();

            //var option = await _context.AnswerOptions
            //                   .FirstOrDefaultAsync(o => o.Id == response.SelectedOptionId);
            if (option != null)
            {
                totalScore += option.Score;
            }
        }

        string riskCategory, investorType;
        string equity, debt, liquid;

        if (totalScore >= 0 && totalScore <= 160)
        {
            riskCategory = "Low";
            investorType = "Very Cautious Investor";
            equity = "0-20%"; debt = "40-80%"; liquid = "40-50%";
        }
        else if (totalScore >= 161 && totalScore <= 240)
        {
            riskCategory = "Moderately Low";
            investorType = "Cautious Investor";
            equity = "20-40%"; debt = "30-70%"; liquid = "30-40%";
        }
        else if (totalScore >= 241 && totalScore <= 320)
        {
            riskCategory = "Moderate";
            investorType = "Moderate Investor";
            equity = "40-60%"; debt = "20-50%"; liquid = "20-30%";
        }
        else if (totalScore >= 321 && totalScore <= 400)
        {
            riskCategory = "Moderately High";
            investorType = "Aggressive Investor";
            equity = "60-75%"; debt = "10-30%"; liquid = "10-20%";
        }
        else if (totalScore >= 401 && totalScore <= 480)
        {
            riskCategory = "High";
            investorType = "Very Aggressive Investor";
            equity = "75-100%"; debt = "0-15%"; liquid = "0-10%";
        }
        else
        {
            riskCategory = "Unknown"; investorType = "Unknown";
            equity = "-"; debt = "-"; liquid = "-";
        }

        return Ok(new
        {
            TotalScore = totalScore,
            RiskCategory = riskCategory,
            InvestorType = investorType,
            EquityAllocation = equity,
            DebtAllocation = debt,
            LiquidAllocation = liquid
        });

    }

}