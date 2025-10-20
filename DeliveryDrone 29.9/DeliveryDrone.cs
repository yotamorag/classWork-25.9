using DeliveryDrone_29._9;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryDrone_29._9
{
    internal class DeliveryDrone
    {
        private string Id;
        private double MaxWeightKg;
        private double BatteryPercentage;
        private int CurrentAltitude;
        private string Status;

        public DeliveryDrone(string id, double maxWeightCapacity)
        {
            BatteryPercentage = 100;
            CurrentAltitude = 0;
            Status = "grounded";
            Id = id;
            MaxWeightKg = maxWeightCapacity;
            if (id == "")
            {
                throw new ArgumentNullException("ID connot be empty");
            }
            if (maxWeightCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException("maxWeightCapacity weight cannot be smaller than zero");
            }
        }

        public DeliveryResult TakeOff()
        {
            if (BatteryPercentage < 30)
            {
                return DeliveryResult.Failure("Battery too low for takeoff.");
            }
            if (Status != "Grounded")
            {
                throw new InvalidOperationException("Drone can only take off from Grounded state.");
            }
            CurrentAltitude = 50;
            Status = "InFlight";
            return DeliveryResult.Success("Drone successfully took off.");
        }

        public DeliveryResult AssignDelivery(double packageWeight, int distanceKm)
        {
            if (packageWeight > MaxWeightKg)
            {
                return DeliveryResult.Failure("package weight in greater than possible");
            }
            double estimatedBattery = distanceKm * 5;
            if (estimatedBattery > BatteryPercentage)
            {
                return DeliveryResult.Failure("Not enough battery for the estimated distance.");
            }
            if (Status != "InFlight")
            {
                throw new InvalidOperationException("Drone can only return home when InFlight.");
            }
            BatteryPercentage -= estimatedBattery;
            Status = "ReturningHome";

            return DeliveryResult.Success($"Drone is returning home. Battery reduced by {estimatedBattery}%.");
        }


        public void Land()
        {
            if (Status != "ReturningHome")
            {
                throw new InvalidOperationException("Drone can only land when he is in returnung home status.");
            }
            CurrentAltitude = 0;
            Status = "Grounded";

        }
    }

}
