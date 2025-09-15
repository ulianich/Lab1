using Microsoft.VisualStudio.TestTools.UnitTesting;
using Library;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LibraryTests
{
    [TestClass]
    public class CriterionTests
    {
        private List<string> testWords = new List<string>
        {
            "кот", "дом", "рот", "сом", "мир", "пар",
            "лиса", "носок", "пятно", "книга", "солнце"
        };

        [TestMethod]
        public void CheckCriteria_ReturnsFalseForWrongLength()
        {
            // Arrange
            var criterion = new criterion(testWords);

            // Act
            var result = criterion.CheckCrtiteria("длинноеслово");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CheckCriteria_ReturnsFalseForWrongLetter()
        {
            // Arrange
            var criterion = new criterion(testWords);
            var invalidWord = "xxx";

            // Act
            var result = criterion.CheckCrtiteria(invalidWord);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Next_AlternatesWordLength()
        {
            // Arrange
            var criterion = new criterion(testWords);
            var initialLength = criterion.Length;

            // Act
            criterion.Next();
            var lengthAfterFirstCall = criterion.Length;
            criterion.Next();
            var lengthAfterSecondCall = criterion.Length;

            // Assert
            Assert.AreEqual(initialLength, lengthAfterFirstCall);
            Assert.AreEqual(initialLength + 1, lengthAfterSecondCall);
        }
    }

    [TestClass]
    public class DictionaryGameTests
    {
        private const string TestDictionaryPath = "..\\..\\..\\..\\TestDictionary.txt";

        [TestInitialize]
        public void Setup()
        {
            // Create a test dictionary file
            File.WriteAllLines(TestDictionaryPath, new[]
            {
                "кот",
                "дом",
                "лиса",
                "слон",
                "очки"
            });
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Delete the test dictionary file
            if (File.Exists(TestDictionaryPath))
            {
                File.Delete(TestDictionaryPath);
            }
        }

        [TestMethod]
        public void Constructor_LoadsDictionaryFromFile()
        {
            // Arrange & Act
            var game = new DictionaryGame();

            // Assert
            Assert.IsTrue(game.FullDictionary.Count > 0);
            Assert.IsTrue(game.FullDictionary.All(word => word.Length >= 3));
            Assert.IsNotNull(game.Criterion);
        }

        [TestMethod]
        public void Save_WritesDictionaryToFile()
        {
            // Arrange
            var game = new DictionaryGame();
            var newWord = "новоеслово";
            game.FullDictionary.Add(newWord);

            // Act
            game.Save();

            // Assert
            var fileContent = File.ReadAllLines(game.DictionaryPath);
            Assert.IsTrue(fileContent.Contains(newWord));
        }
    }
}