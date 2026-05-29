using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class AnonymousTokenService
    {
        AnonymousTokenRepository tokenRepo =
            new AnonymousTokenRepository();

        // ===================================
        // ADD TOKEN
        // ===================================

        public int AddToken(
            AnonymousToken token)
        {
            return tokenRepo
                .AddToken(
                token);
        }

        // ===================================
        // GET BY TOKEN
        // ===================================

        public AnonymousToken GetByToken(
            string trackingToken)
        {
            return tokenRepo
                .GetByToken(
                trackingToken);
        }
    }
}