using System.Runtime.Serialization;

namespace Survey
{
    public class Results
    {
        public int[] Marks = new int[5];
        public int NumberOfRates
        {
            get
            {
                return Marks[0] + Marks[1] + Marks[2] + Marks[3] + Marks[4];
            }
        }
        public double Average
        {
            get
            {
                int Sum = 0;
                for (int i = 0; i < Marks.Length; i++) 
                    Sum += Marks[i] * (i + 1);
                return (double)Sum / NumberOfRates; 
            }
        }
        public int this[int i]
        {
            get
            {
                return Marks[i];
            }
        }

        public Results() { }
        public Results(string fn)
        {
            try
            {
                using (StreamReader sr = new StreamReader(fn))
                {
                    sr.ReadLine();
                    for (int i = 0; i < Marks.Length; i++)
                    {
                        sr.ReadLine();
                        Marks[i] = int.Parse(sr.ReadLine());
                    }
                }
            } catch 
            {
                throw new InvalidDataException("Неподходящее содержимое файла. Загрузить можно только сохранённые до этого данные.");      
            }
        }

        public void AddMark(int MarkIndex)
        {
            if (MarkIndex < 0 || MarkIndex > 4)
                throw new ArgumentOutOfRangeException("Можно добавить только оценку по индексам 0-4");
            else
                Marks[MarkIndex]++;
        }
        public string GetPercent(int Mark)
        {
            if (Mark > 5 || Mark < 1)
                throw new ArgumentException("Процент можно рассчитать только по оценкам 1-5");
            return $"{Math.Round(((double)Marks[Mark - 1] / NumberOfRates * 100),2)}%";
        }
        public void WriteToFile(string fn)
        {
            using (StreamWriter sw = new StreamWriter(fn, false))
            {
                string Text = $"Какие оценки поставили ИСПО?\n" +
                    $"1 балл\n {Marks[0]}\n2 балла\n {Marks[1]}\n" +
                    $"3 балла\n {Marks[2]}\n4 балла\n {Marks[3]}\n" +
                    $"5 балллов\n {Marks[4]}";
                sw.Write(Text);
            }
        }
    }
}
