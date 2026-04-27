using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Assets.Scripts
{
    class FileOnLuyen
    {
        //Câu 1
        int CalcScore(List<string> actions)
        {
            int score = 0, combo = 0;

            foreach (var a in actions)
            {
                if (a == "kill")
                {
                    combo++;
                    score += (combo >= 3) ? 20 : 10;
                }
                else if (a == "death")
                {
                    combo = 0;
                }
            }

            return score;
        }

        /*  var actions = new List<string>
          {
              "kill", "kill", "kill", "kill", "death", "kill"
          };*/

        //Câu 2
        (int x, int y) Move(int x, int y, string action)
        {
            int newX = x;
            int newY = y;

            if (action == "up") newY--;
            else if (action == "down") newY++;
            else if (action == "left") newX--;
            else if (action == "right") newX++;

            // kiểm tra có ra ngoài map 5x5 không
            if (newX < 0 || newX > 4 || newY < 0 || newY > 4)
                return (x, y); // không hợp lệ → giữ nguyên

            return (newX, newY);
        }

        //Câu 3
        enum GameState {
            Menu,
            Playing,
            Paused,
            GameOver
        }

        bool CanPlayerMove(GameState state)
        {
            return state == GameState.Playing;
        }

    }
    
}
