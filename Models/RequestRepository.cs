using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment1.Models
{
    public static class RequestRepository
    {

        private static List<Request> _requestsRepo;

        // retreiving all the requests
        public static IEnumerable<Request> GetAllRequests() => _requestsRepo;

        //initializing the request repo
        static RequestRepository(){
            _requestsRepo = new List<Request>();
        }

        //adding requesting to the request repository
        public static Request AddRequest(Request request)
        {
            foreach(var req in _requestsRepo){
                if (req.Email != request.Email)
                {
                     _requestsRepo.Add(request);
                     return request;
                }
            }
            return null;
        }

    }
}