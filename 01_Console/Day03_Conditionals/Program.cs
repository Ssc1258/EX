// 컴퓨터가 1에서 100사이의 랜덤한 숫자 하나 고르기
// 플레이어가 숫자를 맞출 때까지 반복해서 입력을 받습니다.
// 숫자가 아니거나 범위를 벗어나면 그냥 재입력
// 입력한 숫자가 랜덤 숫자보다 작으면 "UP!", 크면 "DOWN!"출력
// 숫자를 못맞췄을 경우 플레이어는 10~15사이의 데미지를 입는다.
// 플레이어의 최대 체력은 100.
// 플레이어의 체력이 남아있을 때 정답을 맞추면 "정답! N번만에 맞췄습니다"라고 출력 후 종료
// 프레이어의 체력이 0이하가 되면 "게임 오버! 정답은 N이었습니다."라고 출력 후 종료

namespace Day03_Conditionals{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day03");

            Random random = new Random();
            int randomInt = random.Next(1,101);
            int playerHp = 100;
            int cnt = 0;

            bool success = false;

            while (!success)
            {
                if (playerHp <= 0)
                {
                    Console.WriteLine($"게임 오버! 정답은 {randomInt}이었습니다.");
                    success = true;
                }
                Console.Write("숫자를 입력하시오: ");
                string? num = Console.ReadLine();
                int.TryParse(num, out int number);
                int Damage = random.Next(10,16);

                if (0 < number && number < 101)
                {
                    if (number == randomInt)
                    {
                        Console.WriteLine($"정답입니다. 랜덤한 숫자는 {randomInt}이었습니다! {cnt}번만에 맞췄습니다.");
                        success = true;
                    }
                    else if (number > randomInt)
                    {
                        Console.WriteLine("Down!");
                        playerHp -= Damage;
                        cnt++;
                        Console.WriteLine($"플레이어 체력: {playerHp}");
                    }
                    else if (number < randomInt)
                    {
                        Console.WriteLine("Up!");
                        playerHp -= Damage;
                        cnt++;
                        Console.WriteLine($"플레이어 체력: {playerHp}");
                    }   
                }
            }
            Console.ReadKey();
        }
    }
}