using System;
using System.Web.Http;
using TaxCalculator.Models;

//SINCE IM CLOSE TO OUT OF TIME. FOR ASSIGNMENT 6, ADD A DIFFERENCE BETWEEN SINGLE AND MARRIED INCOME RATES. FINISH STATE RATES. FIX UI

namespace TaxCalculator.Controllers
{
    public class TaxController : ApiController
    {
        [HttpPost]
        public IHttpActionResult Post([FromBody] TaxInfoInput request)
        {
            if (request == null)
            {
                return BadRequest("Request body is required.");
            }

            if (request.Income < 0)
            {
                return BadRequest("Income must be zero or greater.");
            }

            var stateCode = request.State?.Trim();

            if (string.IsNullOrWhiteSpace(stateCode) || stateCode.Length != 2)
            {
                return BadRequest("State must be a two letter code.");
            }

            var federalTax = FederalTaxRate(request.Income);
            var stateRate = StateTaxRate(stateCode);
            var stateTax = request.Income * stateRate;

            var result = new TaxResults
            {
                FederalTax = federalTax,
                StateTax = stateTax,
                NetIncome = request.Income - (federalTax + stateTax)
            };

            return Ok(result);
        }

        private decimal FederalTaxRate(decimal income) //2025 Tax Rates from income bracket, sources by https://www.nerdwallet.com/taxes/learn/federal-income-tax-brackets
        {
            decimal tax = 0m;
            if (income > 0)
            {
                decimal taxableInBracket = Math.Min(income, 11925m);
                tax += taxableInBracket * 0.10m;
            }
            if (income > 11925)
            {
                decimal taxableInBracket = Math.Min(income - 11925m, 48475m - 11925m);
                tax += taxableInBracket * 0.12m;
            }
            if (income > 48475)
            {
                decimal taxableInBracket = Math.Min(income - 48475m, 103350m - 48475m);
                tax += taxableInBracket * 0.22m;
            }
            if (income > 103350)
            {
                decimal taxableInBracket = Math.Min(income - 103350m, 197300m - 103350m);
                tax += taxableInBracket * 0.24m;
            }
            if (income > 197300)
            {
                decimal taxableInBracket = Math.Min(income - 197300m, 250525m - 197300m);
                tax += taxableInBracket * 0.32m;
            }
            if (income > 250525)
            {
                decimal taxableInBracket = Math.Min(income - 250525m, 626350m - 250525m);
                tax += taxableInBracket * 0.35m;
            }
            if (income > 626350)
            {
                decimal taxableInBracket = income - 626350m;
                tax += taxableInBracket * 0.37m;
            }
            return tax;
        }

        private decimal StateTaxRate(string state) //2025 Tax Rates from States, sources by https://taxfoundation.org/data/all/state/state-income-tax-rates/
        {
            switch (state.ToUpperInvariant())
            {
                case "AK": return 0.00m; // Alaska
                case "AL": return 0.05m; //Alabama
                case "AR": return 0.039m; // Arkansas
                case "AZ": return 0.025m; //Arizona
                case "CA": return 0.133m; //California
                case "CO": return 0.044m; //Colorado
                case "CT": return 0.0699m; //Conneticut 
                case "DE": return 0.066m; //Deleware
                case "DC": return 0.1075m; // District of Columbia
                case "FL": return 0.00m; //Florida
                case "GA": return 0.0539m; //Georgia
                case "HI": return 0.11m; //Hawaii
                case "IA": return 0.038m; //Iowa
                case "ID": return 0.05695m; //Idaho
                case "IL": return 0.0495m; //Illinois
                case "IN": return 0.03m; //Indiana
                case "KS": return 0.0558m; //Kansas
                case "KY": return 0.04m; //Kentucky
                case "LA": return 0.03m; //Louisiana
                case "MA": return 0.09m; //Masassachussets
                case "ME": return 0.0715m; //Maine
                case "MD": return 0.0575m; //Maryland
                case "MI": return 0.0425m; //Michigan
                case "MN": return 0.0985m; //Minnisota 
                case "MO": return 0.047m; //Missouri
                case "MS": return 0.044m; //Mississippi
                case "MT": return 0.059m; //Montana
                case "NC": return 0.0425m; //North Carolina
                case "ND": return 0.025m; //North Dakota
                case "NE": return 0.052m; //Nebraska
                case "NH": return 0.00m; //New Hampshire
                case "NJ": return 0.1075m; //New Jersey
                case "NM": return 0.059m; //New Mexico
                case "NV": return 0.00m; //Nevada
                case "NY": return 0.109m; //New York
                case "OH": return 0.035m; //Ohio
                case "OK": return 0.0475m; //Oklahoma
                case "OR": return 0.099m; //Oregon
                case "PA": return 0.0307m; //Pennsylvania
                case "RI": return 0.0599m; //Rhode Island
                case "SC": return 0.00m; //South Carolina
                case "SD": return 0.00m; //South Dakota
                case "TN": return 0.00m; //Tennessee 
                case "TX": return 0.00m; //Texas
                case "UT": return 0.0455m; //Utah
                case "VA": return 0.0575m; //Virginia
                case "VT": return 0.0875m; //Vermont
                case "WA": return 0.00m; //Washington
                case "WI": return 0.0765m; //
                case "WV": return 0.0482m; //West Virginia
                case "WY": return 0.00m; //Wyoming
                default: return -1;
            }
        }
    }
}
