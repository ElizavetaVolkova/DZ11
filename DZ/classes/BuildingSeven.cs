using DZ.attributes;
namespace DZ.classes
{
    [DeveloperInfo("Волкова Е.А.", "ООО 'Лучшие застройщики Казани")]
    public class BuildingSeven
    {
        private readonly Guid uniqueNumber;
        private double height;
        private int floorCount;
        private int apartmentCount;
        private int entranceCount;

        public BuildingSeven(double height, int floorCount, int apartmentCount, int entranceCount)
        {
            uniqueNumber = Guid.NewGuid();
            Height = height;
            FloorCount = floorCount;
            ApartmentCount = apartmentCount;
            EntranceCount = entranceCount;
        }

        public Guid UniqueNumber => uniqueNumber;

        public double Height
        {
            get => height;
            set
            {
                if (value >= 0)
                    height = value;
                else
                    throw new ArgumentException("Высота должна быть положительной");
            }
        }

        public int FloorCount
        {
            get => floorCount;
            set
            {
                if (value > 0)
                    floorCount = value;
                else
                    throw new ArgumentException("Количество этажей должно быть больше нуля");
            }
        }

        public int ApartmentCount
        {
            get => apartmentCount;
            set
            {
                if (value >= 0)
                    apartmentCount = value;
                else
                    throw new ArgumentException("Количество квартир не может быть отрицательным");
            }
        }

        public int EntranceCount
        {
            get => entranceCount;
            set
            {
                if (value > 0)
                    entranceCount = value;
                else
                    throw new ArgumentException("Количество подъездов должно быть больше нуля");
            }
        }

        public double GetFloorHeight()
        {
            return FloorCount != 0 ? Height / FloorCount : 0;
        }

        public int GetApartmentCountPerEntrance()
        {
            return EntranceCount != 0 ? ApartmentCount / EntranceCount : 0;
        }

        public int GetApartmentCountPerFloor()
        {
            return FloorCount != 0 ? ApartmentCount / FloorCount : 0;
        }

        public override string ToString()
        {
            return $"Здание #{UniqueNumber}: высота {height}m, \nколичество этажей: {floorCount}," +
                $" \nКоличество подъездов: {entranceCount}, \nколичество квартир: {apartmentCount}";
        }
    }
}