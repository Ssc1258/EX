namespace Project;

using System;
using System.Text;
using System.Threading;
using System.Collections.Generic;

class Program
{
    static bool isRunning = true;

    // 메뉴 항목
    static string[] menu =
    {
        "낚시 시작",
        "물고기 인벤토리",
        "플레이어 정보",
        "게임 종료"
    };

    // 물고기 데이터
    static string[] fishNames =
    {
        "붕어",
        "피라미",
        "잉어",
        "메기",
        "쏘가리",
        "무지개송어"
    };

    static int[] fishPrices =
    {
        50,
        30,
        150,
        250,
        400,
        800
    };

    // 물고기 인벤토리
    static List<Fish> fishInventory = new List<Fish>();

    static int selectedMenu = 0;

    // 플레이어 기본 정보
    static string playerName = "낚시꾼";
    static int gold = 1000;
    static int fishingLevel = 1;
    static int fishingExp = 0;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;

        while (isRunning)
        {
            RenderMainMenu();

            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    selectedMenu--;

                    if (selectedMenu < 0)
                        selectedMenu = menu.Length - 1;

                    break;

                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    selectedMenu++;

                    if (selectedMenu >= menu.Length)
                        selectedMenu = 0;

                    break;

                case ConsoleKey.Enter:
                    SelectMenu();
                    break;

                case ConsoleKey.Escape:
                    isRunning = false;
                    break;
            }
        }

        Console.Clear();
        Console.CursorVisible = true;
        Console.WriteLine("게임을 종료합니다.");
    }

    // 메인 메뉴 출력
    static void RenderMainMenu()
    {
        Console.Clear();

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("                                      ");
        Console.WriteLine("          PROJECT : FISHING           ");
        Console.WriteLine("                                      ");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("          낚시의 세계에 오신 것을       ");
        Console.WriteLine("             환영합니다!              ");
        Console.WriteLine();

        for (int i = 0; i < menu.Length; i++)
        {
            if (i == selectedMenu)
            {
                Console.WriteLine($"          ▶ {menu[i]}");
            }
            else
            {
                Console.WriteLine($"            {menu[i]}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("  W / S : 메뉴 이동    ENTER : 선택");
        Console.WriteLine("  ESC   : 종료");
        Console.WriteLine("----------------------------------------");
    }

    // 메뉴 선택
    static void SelectMenu()
    {
        switch (selectedMenu)
        {
            case 0:
                EnterFishingArea();
                break;

            case 1:
                ShowInventory();
                break;

            case 2:
                ShowPlayerInfo();
                break;

            case 3:
                isRunning = false;
                break;
        }
    }

    // 낚시터 입장
        
    static void EnterFishingArea()
    {
        Console.Clear();

        Console.WriteLine("========================================");
        Console.WriteLine("              초보자 호수");
        Console.WriteLine("========================================");
        Console.WriteLine();

        Console.WriteLine("       ~~~~~~~~~~~~~~~~~~~~~~~~~");
        Console.WriteLine("      ~~~~~~~~  ><(((°>  ~~~~~~~~");
        Console.WriteLine("       ~~~~~~~~~~~~~~~~~~~~~~~~~");
        Console.WriteLine("          ~~~~~~~~~~~~~~~~~");
        Console.WriteLine();

        Console.WriteLine("  잔잔한 호수에서 낚시를 시작합니다.");
        Console.WriteLine();

        Console.WriteLine("  [SPACE] 낚싯대 던지기");
        Console.WriteLine("  [ESC]   마을로 돌아가기");

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Escape)
                return;

            if (key == ConsoleKey.Spacebar)
            {
                StartFishing();
                return;
            }
        }
    }

static void StartFishing()
{
    Console.Clear();

    Console.WriteLine("========================================");
    Console.WriteLine("                낚시 중");
    Console.WriteLine("========================================");
    Console.WriteLine();
    Console.WriteLine("  낚싯대를 던졌습니다!");
    Console.WriteLine("  입질을 기다리는 중...");

    Random random = new Random();

    Thread.Sleep(random.Next(2000, 6000));

    Console.Clear();

    Console.WriteLine("========================================");
    Console.WriteLine("                낚시 중");
    Console.WriteLine("========================================");
    Console.WriteLine();
    Console.WriteLine("  !!! 입질이 왔습니다 !!!");
    Console.WriteLine();
    Console.WriteLine("  지금 바로 SPACE를 누르세요!");

    DateTime startTime = DateTime.Now;
    bool success = false;

    while ((DateTime.Now - startTime).TotalMilliseconds < 1500)
    {
        if (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Spacebar)
            {
                success = true;
                break;
            }
        }

        Thread.Sleep(10);
    }

    Console.Clear();

    if (success)
    {
        Console.WriteLine("챔질 성공!");
        Console.WriteLine("물고기가 걸렸습니다!");
        Thread.Sleep(1000);

        if (FightFish(random))
        {
            Console.Clear();
            CatchFish(random);
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("물고기를 놓쳤습니다...");
        }
    }
    else
    {
        Console.WriteLine("챔질 실패!");
        Console.WriteLine("물고기가 도망갔습니다...");
    }

    Console.WriteLine();
    Console.WriteLine("아무 키나 누르면 낚시터로 돌아갑니다.");
    Console.ReadKey(true);
}


// 물고기 획득

static void CatchFish(Random random)
{
    int fishIndex = random.Next(fishNames.Length);

    int fishSize = random.Next(10, 101);

    int price = fishPrices[fishIndex] * fishSize / 30;

    // 물고기를 인벤토리에 저장
    Fish newFish = new Fish(
        fishNames[fishIndex],
        fishSize,
        price
    );

    fishInventory.Add(newFish);

    // 경험치 획득
    fishingExp += 10;

    // 레벨업
    if (fishingExp >= fishingLevel * 100)
    {
        fishingExp -= fishingLevel * 100;
        fishingLevel++;

        Console.WriteLine();
        Console.WriteLine("LEVEL UP!");
        Console.WriteLine($"낚시 레벨이 {fishingLevel}이 되었습니다!");
    }

    Console.WriteLine("========================================");
    Console.WriteLine("               낚시 성공!");
    Console.WriteLine("========================================");
    Console.WriteLine();

    Console.WriteLine($"  획득한 물고기 : {newFish.Name}");
    Console.WriteLine($"  물고기 크기   : {newFish.Size}cm");
    Console.WriteLine($"  예상 판매가   : {newFish.Price}G");

    Console.WriteLine();
    Console.WriteLine("  인벤토리에 물고기가 저장되었습니다!");
    Console.WriteLine("  경험치 +10");
    Console.WriteLine($"  보유 물고기 : {fishInventory.Count}마리");
}


    static bool FightFish(Random random)
    {
        int progress = 0;
        int tension = 30;

        DateTime lastUpdate = DateTime.Now;
        DateTime lastStruggle = DateTime.Now;

        Console.CursorVisible = false;
        Console.Clear();

        // 최초 화면 출력
        Console.WriteLine("========================================");
        Console.WriteLine("             FISHING BATTLE");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("  물고기가 저항하고 있습니다!");
        Console.WriteLine();
        Console.WriteLine("  포획 진행도 :");
        Console.WriteLine("  낚싯줄 장력 :");
        Console.WriteLine();
        Console.WriteLine("  [A] 릴 감기");
        Console.WriteLine("  [D] 릴 풀기");
        Console.WriteLine("  [ESC] 포기");
        Console.WriteLine();
        Console.WriteLine("  상태 :");

        while (progress < 100)
        {
            // 물고기 저항
            if ((DateTime.Now - lastStruggle).TotalMilliseconds > 700)
            {
                tension += random.Next(3, 13);
                lastStruggle = DateTime.Now;
            }

            // 키 입력
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.A)
                {
                    tension += 4;
                    progress += 3;
                }
                else if (key == ConsoleKey.D)
                {
                    tension -= 10;
                }
                else if (key == ConsoleKey.Escape)
                {
                    Console.CursorVisible = true;
                    return false;
                }
            }

            // 장력 자연 감소
            if ((DateTime.Now - lastUpdate).TotalMilliseconds > 100)
            {
                tension -= 1;
                lastUpdate = DateTime.Now;
            }

            tension = Math.Clamp(tension, 0, 100);
            progress = Math.Clamp(progress, 0, 100);

            if (tension < 15)
            {
                progress = Math.Max(0, progress - 1);
            }

            // 낚싯줄 끊어짐
            if (tension > 80)
            {
                Console.SetCursorPosition(0, 14);
                Console.Write("  낚싯줄이 끊어졌습니다!");

                Thread.Sleep(1200);
                Console.CursorVisible = true;
                return false;
            }

            // 포획 진행도 막대
            string progressBar = new string('#', progress / 5)
                + new string('-', 20 - progress / 5);

            // 장력 막대
            string tensionBar = new string('#', tension / 5)
                + new string('-', 20 - tension / 5);

            // 진행도 출력 (6번째 줄)
            Console.SetCursorPosition(0, 6);
            Console.Write($"  포획 진행도 : [{progressBar}] {progress,3}%  ");

            // 장력 출력 (7번째 줄)
            Console.SetCursorPosition(0, 7);
            Console.Write($"  낚싯줄 장력 : [{tensionBar}] {tension,3}%  ");

            // 상태 출력 (13번째 줄)
            Console.SetCursorPosition(9, 13);

            if (tension < 15)
                Console.Write("장력이 너무 낮습니다!       ");
            else if (tension > 65)
                Console.Write("위험! 장력을 낮추세요!      ");
            else
                Console.Write("안정적으로 낚시 중입니다.   ");

            Thread.Sleep(30);
        }

        Console.SetCursorPosition(0, 14);
        Console.Write("  물고기를 끌어올렸습니다!");

        Thread.Sleep(800);

        Console.CursorVisible = true;

        return true;
    }


static void ShowInventory()
{
    int selectedFish = 0;

    while (true)
    {
        Console.Clear();

        Console.WriteLine("========================================");
        Console.WriteLine("             FISH INVENTORY");
        Console.WriteLine("========================================");
        Console.WriteLine();

        Console.WriteLine($"  보유 물고기 : {fishInventory.Count}마리");
        Console.WriteLine($"  보유 골드   : {gold}G");
        Console.WriteLine();

        if (fishInventory.Count == 0)
        {
            Console.WriteLine("  보관 중인 물고기가 없습니다.");
        }
        else
        {
            for (int i = 0; i < fishInventory.Count; i++)
            {
                Fish fish = fishInventory[i];

                string display =
                    $"{fish.Name}  {fish.Size}cm  {fish.Price}G";

                if (i == selectedFish)
                    Console.WriteLine($"  ▶ {display}");
                else
                    Console.WriteLine($"    {display}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("  W / S : 물고기 선택");
        Console.WriteLine("  ENTER : 선택한 물고기 판매");
        Console.WriteLine("  ESC   : 돌아가기");
        Console.WriteLine("----------------------------------------");

        ConsoleKey key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.Escape)
            return;

        if (fishInventory.Count == 0)
            continue;

        if (key == ConsoleKey.W)
        {
            selectedFish--;

            if (selectedFish < 0)
                selectedFish = fishInventory.Count - 1;
        }
        else if (key == ConsoleKey.S)
        {
            selectedFish++;

            if (selectedFish >= fishInventory.Count)
                selectedFish = 0;
        }
        else if (key == ConsoleKey.Enter)
        {
            SellFish(selectedFish);

            if (fishInventory.Count == 0)
                selectedFish = 0;
            else if (selectedFish >= fishInventory.Count)
                selectedFish = fishInventory.Count - 1;
        }
    }
}

static void SellFish(int index)
{
    Fish fish = fishInventory[index];

    gold += fish.Price;

    fishInventory.RemoveAt(index);

    Console.Clear();

    Console.WriteLine("========================================");
    Console.WriteLine("                판매 완료");
    Console.WriteLine("========================================");
    Console.WriteLine();

    Console.WriteLine($"  판매한 물고기 : {fish.Name}");
    Console.WriteLine($"  판매 금액     : {fish.Price}G");
    Console.WriteLine();
    Console.WriteLine($"  현재 골드     : {gold}G");

    Console.WriteLine();
    Console.WriteLine("  아무 키나 누르면 돌아갑니다.");

    Console.ReadKey(true);
}

// 플레이어 정보
static void ShowPlayerInfo()
{
    Console.Clear();

    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("             PLAYER INFO");
    Console.WriteLine("========================================");
    Console.WriteLine();
    Console.WriteLine($"  이름       : {playerName}");
    Console.WriteLine($"  낚시 레벨  : {fishingLevel}");
    Console.WriteLine($"  경험치     : {fishingExp}");
    Console.WriteLine($"  보유 골드  : {gold} G");
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine();
    Console.WriteLine("  아무 키나 누르면 돌아갑니다.");

    Console.ReadKey(true);
}
}
