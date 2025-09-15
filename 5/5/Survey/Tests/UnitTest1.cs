using Survey;
namespace Survey.Tests
{
    [TestClass]
    public class TestClass
    {
        private Results testResults;

        [TestInitialize]
        public void Setup()
        {
            testResults = new Results();
            // Инициализируем тестовые данные: 1x1, 2x2, 3x3, 4x4, 5x5
            for (int i = 0; i < 5; i++)
            {
                testResults.Marks[i] = i + 1;
            }
        }

        [TestMethod]
        public void NumberOfRates_CalculatesCorrectTotal()
        {
            // Arrange (уже сделано в Setup)
            // 1+2+3+4+5 = 15

            // Act
            int total = testResults.NumberOfRates;

            // Assert
            Assert.AreEqual(15, total);
        }

        [TestMethod]
        public void Average_CalculatesCorrectAverage()
        {
            // (1*1 + 2*2 + 3*3 + 4*4 + 5*5) / 15 = 55/15 ≈ 3.666...

            // Act
            double avg = testResults.Average;

            // Assert
            Assert.AreEqual(55.0 / 15, avg, 0.0001);
        }

        [TestMethod]
        public void Indexer_ReturnsCorrectMarkCount()
        {
            // Проверяем для всех 5 оценок
            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(i + 1, testResults[i]);
            }
        }

        [TestMethod]
        public void AddMark_IncrementsCorrectMark()
        {
            // Act
            testResults.AddMark(2); // Добавляем одну "3-ку"

            // Assert
            Assert.AreEqual(4, testResults[2]); // Было 3, стало 4
            Assert.AreEqual(16, testResults.NumberOfRates); // Общее количество увеличилось на 1
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddMark_ThrowsForInvalidIndex()
        {
            testResults.AddMark(-1); // Должно бросить исключение
        }

        [TestMethod]
        public void GetPercent_CalculatesCorrectPercentage()
        {
            // Для наших тестовых данных:
            // 1-ек: 1/15 ≈ 6.666...%

            // Act
            string percent = testResults.GetPercent(1);

            // Assert
            Assert.AreEqual("6,67%", percent);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetPercent_ThrowsForInvalidMark()
        {
            testResults.GetPercent(0); // Должно бросить исключение
        }

        [TestMethod]
        public void WriteToFile_CreatesFileWithCorrectContent()
        {
            // Arrange
            string testFile = "test_output.txt";

            // Act
            testResults.WriteToFile(testFile);

            // Assert
            Assert.IsTrue(File.Exists(testFile));
            string content = File.ReadAllText(testFile);
            StringAssert.Contains(content, "3 балла\n 3"); // Проверяем наличие ожидаемой строки

            // Cleanup
            File.Delete(testFile);
        }

        [TestMethod]
        public void Constructor_FromFile_LoadsDataCorrectly()
        {
            // Arrange
            string testFile = "test_input.txt";
            File.WriteAllText(testFile,
                "Какие оценки поставили ИСПО?\n" +
                "1 балл\n 10\n2 балла\n 20\n" +
                "3 балла\n 30\n4 балла\n 40\n" +
                "5 балллов\n 50");

            // Act
            var loadedResults = new Results(testFile);

            // Assert
            Assert.AreEqual(10, loadedResults[0]);
            Assert.AreEqual(20, loadedResults[1]);
            Assert.AreEqual(30, loadedResults[2]);
            Assert.AreEqual(40, loadedResults[3]);
            Assert.AreEqual(50, loadedResults[4]);

            // Cleanup
            File.Delete(testFile);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void Constructor_FromFile_ThrowsForInvalidFormat()
        {
            // Arrange
            string testFile = "bad_input.txt";
            File.WriteAllText(testFile, "Invalid content");

            // Act
            var loadedResults = new Results(testFile); // Должно бросить исключение

            // Cleanup
            File.Delete(testFile);
        }
    }
}