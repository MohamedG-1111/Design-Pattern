using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder_Pattern
{
    public class Property
    {
        public string Address { get; set; }
        public double Area { get; set; }
        public decimal Price { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }

        public bool HasGarage { get; set; }
        public bool HasGarden { get; set; }
        public bool HasSwimmingPool { get; set; }

        public override string ToString()
        {
            var features = new List<string>();
            if (HasGarage) features.Add("Garage");
            if (HasGarden) features.Add("Garden");
            if (HasSwimmingPool) features.Add("Swimming Pool");

            return $"Address: {Address}, Area: {Area} m², Price: {Price:N0}, " +
                   $"Bedrooms: {Bedrooms}, Bathrooms: {Bathrooms}, " +
                   $"Features: {(features.Count > 0 ? string.Join(", ", features) : "None")}";
        }
    }
}