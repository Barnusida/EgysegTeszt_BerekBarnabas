using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using EgysegTeszt_BerekBarnabas;

namespace EgysegTeszt_BerekBarnabas_Teszt
{
        [TestClass]
        public class RectangleAreaTests
        {
            [TestMethod]
            public void CalculateArea_PositiveNumbers_ReturnsCorrectArea()
            {
                double result = Rectangle.CalculateArea(5, 10);
                Assert.AreEqual(50, result);
            }

            [TestMethod]
            public void CalculateArea_ZeroWidth_ReturnsZero()
            {
                double result = Rectangle.CalculateArea(0, 10);
                Assert.AreEqual(0, result);
            }

            [TestMethod]
            public void CalculateArea_ZeroHeight_ReturnsZero()
            {
                double result = Rectangle.CalculateArea(10, 0);
                Assert.AreEqual(0, result);
            }

            [TestMethod]
            [ExpectedException(typeof(ArgumentException))]
            public void CalculateArea_NegativeWidth_ThrowsException()
            {
                Rectangle.CalculateArea(-5, 10);
            }

            [TestMethod]
            [ExpectedException(typeof(ArgumentException))]
            public void CalculateArea_NegativeHeight_ThrowsException()
            {
                Rectangle.CalculateArea(10, -5);
            }

            [TestMethod]
            public void CalculateArea_LargeNumbers_ReturnsCorrectArea()
            {
                double result = Rectangle.CalculateArea(1000000, 2000000);
                Assert.AreEqual(2000000000000, result);
            }

            [TestMethod]
            public void CalculateArea_DecimalNumbers_ReturnsCorrectArea()
            {
                double result = Rectangle.CalculateArea(4.5, 8.2);
                Assert.AreEqual(36.9, result, 0.0001);
            }
        }
    }
