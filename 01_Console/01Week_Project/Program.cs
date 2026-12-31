using System.Runtime.CompilerServices;

namespace _01Week_Project;

class Program
{
    enum enemyMenu
    {
        공격,
        방어,
        회피
    };

    static void Main(string[] args)
    {
    //적과의 턴제 전투 만들기
    // HP는 100으로 시작
    // 공격을 할 때 상대방에게 5~15의 데미지를 준다.
    // 10%의 확률로 크리티컬이 발생해 2배의 데미지를 준다.
    // 상대방의 HP가 0 이하가 되면 승리한다.
    // 공격을 받았을 때 5% 확률로 "Weakness"상태 이상에 걸리고 상태이상이 걸린 상태에서 데미지를 입으면 2배로 데미지를 입는다.
    // 추가 상태이상을 하나 이상 만들어보기
    
    const int hp = 100;

    int playerHP = hp;
    int enemyHP = hp;

    bool isRunning = true;

    while(isRunning)
    {
        Console.WriteLine("[1] 공격 | [2] 방어 | [3] 회피(확률)");
        Console.Write("선택: ");
        string? menuNum = Console.ReadLine();

        if (menuNum == "1")
        {
            enemyHP -= 10;
        }
        Console.WriteLine($"몬스터 남은 체력: {enemyHP}");

        Random random = new Random();
        enemyMenu enemyChoice = (enemyMenu)random.Next(0,3);

        Console.WriteLine($"적 선택: {enemyChoice}");

        if (enemyChoice == enemyMenu.공격)
        {
            playerHP -= 10;
    
        }
        Console.WriteLine($"플레이어 체력: {playerHP}");

    }  

    Console.ReadKey();
    }
}
