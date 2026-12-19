using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder_Pattern
{
    public class PropertyBuilder
    {
        private Property _property = new Property();

        public PropertyBuilder SetAddress(string address)
        {
            _property.Address = address;
            return this;
        }

        public PropertyBuilder SetArea(double area)
        {
            _property.Area = area;
            return this;
        }

        public PropertyBuilder SetPrice(decimal price)
        {
            _property.Price = price;
            return this;
        }

        public PropertyBuilder SetBedrooms(int bedrooms)
        {
            _property.Bedrooms = bedrooms;
            return this;
        }

        public PropertyBuilder SetBathrooms(int bathrooms)
        {
            _property.Bathrooms = bathrooms;
            return this;
        }

        public PropertyBuilder AddGarage()
        {
            _property.HasGarage = true;
            return this;
        }

        public PropertyBuilder AddGarden()
        {
            _property.HasGarden = true;
            return this;
        }

        public PropertyBuilder AddSwimmingPool()
        {
            _property.HasSwimmingPool = true;
            return this;
        }

        public Property Build()
        {
            if (string.IsNullOrWhiteSpace(_property.Address))
                throw new InvalidOperationException("Address is required.");

            if (_property.Area <= 0)
                throw new InvalidOperationException("Area must be greater than zero.");

            if (_property.Price <= 0)
                throw new InvalidOperationException("Price must be greater than zero.");

            return _property;
        }
    }
}