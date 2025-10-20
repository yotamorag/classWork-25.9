using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryDrone_29._9
{
    internal class DeliveryResult
    {
            public bool IsSuccess { get; }
            public string Message { get; }

            private DeliveryResult(bool isSuccess, string message)
            {
                IsSuccess = isSuccess;
                Message = message;
            }

            public static DeliveryResult Success(string message = "Success")
                => new DeliveryResult(true, message);

            public static DeliveryResult Failure(string message)
                => new DeliveryResult(false, message);
        }
}
