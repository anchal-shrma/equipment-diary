using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment1.Models
{
    public static class Repository
    {
        private static int _count = 0;

        private static List<GuestRequest> _requests;

        public static IEnumerable<GuestRequest> GetAll() => _requests;

        static Repository(){
            _requests = new List<GuestRequest>();
        }

        public static GuestRequest AddRequest(GuestRequest request)
        {
            foreach(var req in _requests){
                if (req.Email != request.Email)
                {
                    request.Id = ++_count;
                     _requests.Add(request);
                     return request;
                }
            }
            return null;
        }

    }
}