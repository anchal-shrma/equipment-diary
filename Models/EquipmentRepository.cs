using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment1.Models
{
    public class EquipmentRepository
    {
        private static int _count = 0;
        private static List<Equipment> _equipments = new List<Equipment>(){
            
        };

        public static IEnumerable<Equipment> GetAllItems() => _equipments;

        public static IEnumerable<Equipment> GetAvailableEquipments() => _equipments.Where(x=>x.Availability == true);


        static EquipmentRepository(){
            // Populate the list with some equipment items
            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "Inspiron 16 Laptop",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Phone,
                Description = "iPhone 13 Pro",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "MacBook Air 13-inch - M1 chip",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "Lenovo Thinkpad L13 Gen2 AMD Laptop",
                Availability = false
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Tablet,
                Description = "iPad Pro (2022) 12.9-inch",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "Dell XPS 15 9510 Laptop",
                Availability = false
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Tablet,
                Description = "Samsung Galaxy Tab S7+",
                Availability = false
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Phone,
                Description = "OnePlus 9 Pro",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "HP Spectre x360 13 Laptop",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Phone,
                Description = "Xiaomi Mi 11",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "ThinkPad L13 Yoga Gen 2 Intel (13') - Black",
                Availability = false
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Phone,
                Description = "Google Pixel 7 Pro Hazel",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Laptop,
                Description = "Inspiron 16 Laptop",
                Availability = true
            });

            _equipments.Add(new Equipment
            {
                Id = GetNextId(),
                Type = EquipmentType.Phone,
                Description = "Samsung Galaxy A54 Black",
                Availability = false
            });
        }

        private static int GetNextId()
        {
            _count++;
            return _count;
        }
        

        // public static Equipment AddRequest(GuestRequest request)
        // {
        //     foreach(var req in _requests){
        //         if (req.Email != request.Email)
        //         {
        //             // request.Id = ++_count;
        //              _requests.Add(request);
        //              return request;
        //         }
        //     }
        //     return null;
        // }

    }
}