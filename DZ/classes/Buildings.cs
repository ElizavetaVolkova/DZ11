namespace DZ.classes
{
    public class Buildings
    {
        private Building[] buildingsArray;
        public Buildings()
        {
            buildingsArray = new Building[10];
            for (int i = 0; i < 10; i++)
            {
                buildingsArray[i] = new Building($"Здание {i + 1}");
            }
        }
        public Building this[int index]
        {
            get
            {
                if (index >= 0 && index < 10)
                {
                    return buildingsArray[index];
                }
                else
                {
                    throw new IndexOutOfRangeException("Номер здания должен быть от 0 до 9");
                }
            }
            set
            {
                if (index >= 0 && index < 10)
                {
                    buildingsArray[index] = value;
                }
                else
                {
                    throw new IndexOutOfRangeException("Номер здания должен быть от 0 до 9");
                }
            }
        }
    }
}
