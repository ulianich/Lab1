using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forms
{
    public enum STATUS { Left, Right, Pause };  //направления движения
    public class Circle
    {
        public int w = 140, h = 140;
        public int x = 1, y = 150;
        public int dx = 1;

        public int minR = 10;

        public Color colorToRight = Color.Red;
        public Color colorToLeft = Color.Blue;

        public STATUS flag = STATUS.Right;		//флаг изменения направления движения


        public void UpdateCircle(int Width)
        {
            if (flag == STATUS.Left) // движение влево
                x -= dx;
            if (flag == STATUS.Right) // движение вправо
                x += dx;

            if (x >= (Width - w)) // если достигли правого края формы
            {
                flag = STATUS.Left; // меняем статус движения на левый
                w -= 5; h -= 5;
            }
            else
            if (x <= 1) // если достигли левого края формы
            {
                flag = STATUS.Right;    // меняем статус движения на правый
                w -= 5; h -= 5;
            }
            if (w / 2 < minR)
            {
                flag = STATUS.Pause;
                w = 140;
                h = 140;
                x = 1;
                y = 150;
                flag = STATUS.Right;
            }
        }

    }
}
