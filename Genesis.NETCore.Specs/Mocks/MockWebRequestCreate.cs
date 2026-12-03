using System;
using System.Net;

namespace Genesis.NetCore.Specs.Mocks
{
    class MockWebRequestCreate : IWebRequestCreate
    {
        static string nextResponse;
        static readonly object lockObject = new object();

        public WebRequest Create(Uri uri)
        {
            string response;
            lock (lockObject)
            {
                response = nextResponse;
            }

            // A new request per call: own request/response streams, safe for concurrent Execute calls.
            return response == null ? null : new MockWebRequest(response);
        }

        public static void SetResponseForNextMockHttpWebRequest(string response)
        {
            lock (lockObject)
            {
                nextResponse = response;
            }
        }
    }
}
