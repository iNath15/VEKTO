using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class BicycleRepository
    {
        private List<Bicycle> Bicycles = [];

        public BicycleRepository()
        {
            Load();
        }

        public void AddBicycle(string brand, int bikeID, Customer owner)
        {
            Bicycles.Add(new Bicycle(brand, bikeID, owner));
            Save();
        }

        public List<Bicycle> GetAll()
        {
            return Bicycles;
        }

        private void Load()
        {
            foreach (string line in FileHandler.Read("./Data/Bicycles.csv"))
            {
                string[] parts = line.Split(';');
                //Bicycles.Add(new Bicycle(parts[0], int.Parse(parts[1]), GetFromID(int.Parse(parts[2]))));
            }
        }

        private void Save()
        {
            List<string> lines = [];
            foreach (Bicycle bicycle in Bicycles)
            {
                lines.Add($"{bicycle.Brand};{bicycle.BikeID}");
            }

            FileHandler.Write("./Data/Bicycles.csv", lines);
        }
    }
}
