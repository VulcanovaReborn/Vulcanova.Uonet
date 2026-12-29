using System;

namespace Vulcanova.Uonet.Api
{
    public class UnexpectedApiResponseException : Exception
    {
        public UnexpectedApiResponseException() : base("Unexpected API response")
        {
        }
    }
}
