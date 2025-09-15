using Microsoft.VisualStudio.TestTools.UnitTesting;
using Forms;
using System.Drawing;

namespace CircleTests
{
    [TestClass]
    public class CircleTests
    {
        private Circle testCircle;

        [TestInitialize]
        public void TestInitialize()
        {
            testCircle = new Circle();
        }

        [TestMethod]
        public void UpdateCircle_ChangesDirectionToLeftAndDecreasesSize_WhenHitsRightBorder()
        {
            // Arrange
            testCircle.flag = STATUS.Right;
            int formWidth = 200;
            testCircle.x = formWidth - testCircle.w;

            // Act
            testCircle.UpdateCircle(formWidth);

            // Assert
            Assert.AreEqual(STATUS.Left, testCircle.flag);
            Assert.AreEqual(135, testCircle.w);
            Assert.AreEqual(135, testCircle.h);
        }

        [TestMethod]
        public void UpdateCircle_ChangesDirectionToRightAndDecreasesSize_WhenHitsLeftBorder()
        {
            // Arrange
            testCircle.flag = STATUS.Left;
            testCircle.x = 0;
            int formWidth = 200;

            // Act
            testCircle.UpdateCircle(formWidth);

            // Assert
            Assert.AreEqual(STATUS.Right, testCircle.flag);
            Assert.AreEqual(135, testCircle.w);
            Assert.AreEqual(135, testCircle.h);
        }

        [TestMethod]
        public void UpdateCircle_ResetsCircle_WhenSizeBelowMinimum()
        {
            // Arrange
            testCircle.w = testCircle.minR * 2 - 1;
            testCircle.h = testCircle.minR * 2 - 1;
            int formWidth = 200;

            // Act
            testCircle.UpdateCircle(formWidth);

            // Assert
            Assert.AreEqual(140, testCircle.w);
            Assert.AreEqual(140, testCircle.h);
            Assert.AreEqual(1, testCircle.x);
            Assert.AreEqual(150, testCircle.y);
            Assert.AreEqual(STATUS.Right, testCircle.flag);
        }

        [TestMethod]
        public void UpdateCircle_DoesNotMove_WhenPaused()
        {
            // Arrange
            testCircle.flag = STATUS.Pause;
            int initialX = testCircle.x;
            int formWidth = 500;

            // Act
            testCircle.UpdateCircle(formWidth);

            // Assert
            Assert.AreEqual(initialX, testCircle.x);
        }
    }
}