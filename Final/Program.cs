using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartGymManagement
{
    // ---------- Member and Progress ----------
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double WeightKg { get; set; }
        public double HeightM { get; set; }
        public double BMI => HeightM > 0 ? WeightKg / (HeightM * HeightM) : 0;
        public override string ToString() => $"ID:{Id} Name:{Name} Weight:{WeightKg}kg Height:{HeightM}m BMI:{BMI:F2}";
    }

    public class Progress
    {
        public int MemberId { get; set; }
        public string MetricName { get; set; }
        public double Value { get; set; }
        public override string ToString() => $"MemberId:{MemberId} Metric:{MetricName} Value:{Value}";
    }

    // ---------- Linked List for Members ----------
    public class MemberNode
    {
        public Member Data;
        public MemberNode Next;
        public MemberNode(Member m) { Data = m; Next = null; }
    }

    public class MemberLinkedList
    {
        public MemberNode Head;

        public void Add(Member m)
        {
            var node = new MemberNode(m);
            if (Head == null) { Head = node; return; }
            var cur = Head;
            while (cur.Next != null) cur = cur.Next;
            cur.Next = node;
        }

        public bool RemoveById(int id)
        {
            if (Head == null) return false;
            if (Head.Data.Id == id) { Head = Head.Next; return true; }
            var prev = Head;
            var cur = Head.Next;
            while (cur != null)
            {
                if (cur.Data.Id == id)
                {
                    prev.Next = cur.Next;
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }

        public Member FindById(int id)
        {
            var cur = Head;
            while (cur != null)
            {
                if (cur.Data.Id == id) return cur.Data;
                cur = cur.Next;
            }
            return null;
        }

        public IEnumerable<Member> Traverse()
        {
            var cur = Head;
            while (cur != null)
            {
                yield return cur.Data;
                cur = cur.Next;
            }
        }
    }

    // ---------- Member Repository (Binary Search & Name Search) ----------
    public class MemberRepository
    {
        private List<Member> sortedById = new List<Member>();
        public MemberRepository(IEnumerable<Member> initial)
        {
            sortedById = initial.OrderBy(m => m.Id).ToList();
        }

        public void Add(Member m)
        {
            int i = sortedById.BinarySearch(m, Comparer<Member>.Create((a, b) => a.Id.CompareTo(b.Id)));
            if (i < 0) i = ~i;
            sortedById.Insert(i, m);
        }

        public bool RemoveById(int id)
        {
            int idx = BinarySearchById(id);
            if (idx >= 0) { sortedById.RemoveAt(idx); return true; }
            return false;
        }

        public Member SearchById(int id)
        {
            int idx = BinarySearchById(id);
            return idx >= 0 ? sortedById[idx] : null;
        }

        public List<Member> SearchByName(string namePart)
        {
            return sortedById.Where(m => m.Name.IndexOf(namePart, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        private int BinarySearchById(int id)
        {
            int lo = 0, hi = sortedById.Count - 1;
            while (lo <= hi)
            {
                int mid = lo + ((hi - lo) / 2);
                if (sortedById[mid].Id == id) return mid;
                if (sortedById[mid].Id < id) lo = mid + 1;
                else hi = mid - 1;
            }
            return -1;
        }

        public IEnumerable<Member> GetAll() => sortedById;
    }

    // ---------- Queue for Trainer ----------
    public class TrainerQueueSystem
    {
        private Queue<int> trainerQueue = new Queue<int>();
        public void Enqueue(int memberId) => trainerQueue.Enqueue(memberId);
        public int? Dequeue() => trainerQueue.Count > 0 ? (int?)trainerQueue.Dequeue() : null;

        public IEnumerable<int> ViewQueue() => trainerQueue.ToArray();
        public int Count => trainerQueue.Count;
    }

    // ---------- Stack for Locker ----------
    public class WorkoutSessionStack
    {
        private Stack<string> exerciseStack = new Stack<string>();

        public void Push(string exercise)
        {
            exerciseStack.Push(exercise);
        }

        public string Pop()
        {
            return exerciseStack.Count > 0 ? exerciseStack.Pop() : null;
        }

        public string Peek()
        {
            return exerciseStack.Count > 0 ? exerciseStack.Peek() : null;
        }

        public IEnumerable<string> ViewStack()
        {
            return exerciseStack.ToArray();
        }

        public int Count => exerciseStack.Count;
    }


    // ---------- Workout Plan with Undo/Redo ----------
    public class WorkoutPlan
    {
        private List<string> currentPlan = new List<string>();
        private Stack<List<string>> undoStack = new Stack<List<string>>();
        private Stack<List<string>> redoStack = new Stack<List<string>>();

        private List<string> ClonePlan(List<string> plan) => new List<string>(plan);

        private void SaveStateForUndo()
        {
            undoStack.Push(ClonePlan(currentPlan));
            redoStack.Clear();
        }

        public void AddExercise(string ex) { SaveStateForUndo(); currentPlan.Add(ex); }
        public bool RemoveExercise(string ex) { if (!currentPlan.Contains(ex)) return false; SaveStateForUndo(); currentPlan.Remove(ex); return true; }
        public bool Undo() { if (undoStack.Count == 0) return false; redoStack.Push(ClonePlan(currentPlan)); currentPlan = undoStack.Pop(); return true; }
        public bool Redo() { if (redoStack.Count == 0) return false; undoStack.Push(ClonePlan(currentPlan)); currentPlan = redoStack.Pop(); return true; }
        public IEnumerable<string> ViewPlan() => currentPlan.AsReadOnly();
    }

    // ---------- Progress Sorting ----------
    public static class ProgressSorter
    {
        public static void BubbleSort(List<Progress> list, Func<Progress, double> selector)
        {
            int n = list.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    // Compare based on the property we selected
                    if (selector(list[j]) > selector(list[j + 1]))
                    {
                        // Swap
                        var tmp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = tmp;
                    }
                }
            }
        }

        public static void QuickSort(List<Progress> list)
        {
            QuickSortInternal(list, 0, list.Count - 1);
        }

        private static void QuickSortInternal(List<Progress> list, int low, int high)
        {
            if (low < high)
            {
                int p = Partition(list, low, high);
                QuickSortInternal(list, low, p - 1);
                QuickSortInternal(list, p + 1, high);
            }
        }

        private static int Partition(List<Progress> list, int low, int high)
        {
            var pivot = list[high].Value;
            int i = low - 1;
            for (int j = low; j < high; j++)
                if (list[j].Value <= pivot) { i++; var tmp = list[i]; list[i] = list[j]; list[j] = tmp; }
            var tmp2 = list[i + 1]; list[i + 1] = list[high]; list[high] = tmp2;
            return i + 1;
        }
    }

    // ---------- Main Program ----------
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Smart Gym Management System ===");

            var members = new List<Member>
            {
                new Member{Id=1, Name="Alice", WeightKg=62, HeightM=1.65},
                new Member{Id=2, Name="Bob", WeightKg=85, HeightM=1.78},
                new Member{Id=3, Name="Charlie", WeightKg=72, HeightM=1.7},
                new Member{Id=4, Name="Diana", WeightKg=55, HeightM=1.60},
            };

            var repo = new MemberRepository(members);
            var linkedList = new MemberLinkedList();
            foreach (var m in members) linkedList.Add(m);

            var trainerQueue = new TrainerQueueSystem();
            var lockerStack = new WorkoutSessionStack();
            var plan = new WorkoutPlan();

            var progresses = new List<Progress>
            {
                new Progress{MemberId=101, MetricName="BenchPressMax", Value=80},
                new Progress{MemberId=205, MetricName="BenchPressMax", Value=110},
                new Progress{MemberId=150, MetricName="BenchPressMax", Value=95},
                new Progress{MemberId=300, MetricName="BenchPressMax", Value=60},
            };

            bool exit = false;
            while (!exit)
            {

                Console.WriteLine("\nChoose module:");
                Console.WriteLine("1. Member Search (Binary Search) \t2. Trainer Queue (FIFO) \t3. Workout Session History (Stack) \t4. Member Linked List (Add/Remove) \t5. Progress Sorting \t6. Workout Plan Undo/Redo \t0. Exit");

                Console.Write("Option: ");
                var opt = Console.ReadLine();
                Console.WriteLine();

                switch (opt)
                {
                    case "1": ModuleMemberSearch(repo); break;
                    case "2": ModuleTrainerQueue(trainerQueue, repo); break;
                    case "3": ModuleWorkoutSessionStack(lockerStack); break;
                    case "4": ModuleLinkedList(linkedList, repo); break;
                    case "5": ModuleProgressSorting(progresses); break;
                    case "6": ModuleWorkoutPlan(plan); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
            Console.WriteLine("Goodbye!");
        }

        // --- UI Methods (Member Search / Queue / Stack / LinkedList / Sorting / Plan) ---
        static void ModuleMemberSearch(MemberRepository repo)
        {
            Console.WriteLine("--- Member Search ---");
            Console.WriteLine("a) Search by ID");
            Console.WriteLine("b) Search by Name");
            Console.WriteLine("c) List all");
            Console.Write("Choice: ");
            var c = Console.ReadLine();
            if (c == "a") { Console.Write("ID: "); if (int.TryParse(Console.ReadLine(), out int id)) { var m = repo.SearchById(id); Console.WriteLine(m ?? new Member { Name = "Not found" }); } }
            else if (c == "b") { Console.Write("Name part: "); var p = Console.ReadLine(); var list = repo.SearchByName(p); foreach (var m in list) Console.WriteLine(m); if (!list.Any()) Console.WriteLine("No match found."); }
            else if (c == "c") foreach (var m in repo.GetAll()) Console.WriteLine(m);
            else Console.WriteLine("Invalid choice.");
        }

        static void ModuleTrainerQueue(TrainerQueueSystem queue, MemberRepository repo)
        {
            Console.WriteLine("--- Trainer Queue ---");
            Console.WriteLine("a) Join queue");
            Console.WriteLine("b) Serve next");
            Console.WriteLine("c) View queue");
            Console.Write("Choice: ");
            var c = Console.ReadLine();

            if (c == "a")
            {
                Console.Write("Member ID: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    if (repo.SearchById(id) != null)
                    {
                        queue.Enqueue(id);
                        Console.WriteLine($"Member {id} joined the queue.");
                    }
                    else Console.WriteLine("Member not found.");
                }
            }
            else if (c == "b")
            {
                var served = queue.Dequeue();
                Console.WriteLine(served.HasValue ? $"Served member ID {served.Value}" : "Queue is empty.");
            }
            else if (c == "c")
            {
                var arr = queue.ViewQueue().ToArray();
                if (arr.Length == 0)
                {
                    Console.WriteLine("Queue is empty.");
                }
                else
                {
                    Console.WriteLine("Queue (Front -> Back):");
                    foreach (var id in arr)
                    {
                        var member = repo.SearchById(id);
                        Console.WriteLine(member != null ? $"{member.Name} (ID {id})" : $"ID {id}");
                    }
                }
            }
            else Console.WriteLine("Invalid choice.");
        }


        static void ModuleWorkoutSessionStack(WorkoutSessionStack stack)
        {
            Console.WriteLine("--- Workout Session History (Stack) ---");
            Console.WriteLine("a) Add exercise (push)");
            Console.WriteLine("b) Undo last exercise (pop)");
            Console.WriteLine("c) View current exercise (peek)");
            Console.WriteLine("d) View session history");
            Console.Write("Choice: ");

            var c = Console.ReadLine();

            if (c == "a")
            {
                Console.Write("Exercise name: ");
                var ex = Console.ReadLine();
                stack.Push(ex);
                Console.WriteLine("Exercise added to session.");
            }
            else if (c == "b")
            {
                var removed = stack.Pop();
                Console.WriteLine(removed != null
                    ? $"Last exercise removed: {removed}"
                    : "No exercises to undo.");
            }
            else if (c == "c")
            {
                var current = stack.Peek();
                Console.WriteLine(current != null
                    ? $"Current exercise: {current}"
                    : "No exercise in session.");
            }
            else if (c == "d")
            {
                if (stack.Count == 0)
                {
                    Console.WriteLine("Session is empty.");
                }
                else
                {
                    Console.WriteLine("Workout Session (Latest → Oldest):");
                    foreach (var ex in stack.ViewStack())
                        Console.WriteLine(ex);
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }


        static void ModuleLinkedList(MemberLinkedList list, MemberRepository repo)
        {
            Console.WriteLine("--- Member Linked List ---");
            Console.WriteLine("a) Add");
            Console.WriteLine("b) Remove");
            Console.WriteLine("c) Find");
            Console.WriteLine("d) List all");
            Console.Write("Choice: ");
            var c = Console.ReadLine();
            if (c == "a") { Console.Write("ID: "); if (!int.TryParse(Console.ReadLine(), out int id)) return; Console.Write("Name: "); var n = Console.ReadLine(); Console.Write("Weight(kg): "); double.TryParse(Console.ReadLine(), out double w); Console.Write("Height(m): "); double.TryParse(Console.ReadLine(), out double h); var m = new Member { Id = id, Name = n, WeightKg = w, HeightM = h }; list.Add(m); repo.Add(m); Console.WriteLine("Added."); }
            else if (c == "b") { Console.Write("ID: "); if (!int.TryParse(Console.ReadLine(), out int id)) return; var ok = list.RemoveById(id); if (ok) { repo.RemoveById(id); Console.WriteLine("Removed."); } else Console.WriteLine("Not found."); }
            else if (c == "c") { Console.Write("ID: "); if (!int.TryParse(Console.ReadLine(), out int id)) return; var m = list.FindById(id); Console.WriteLine(m ?? new Member { Name = "Not found" }); }
            else if (c == "d") foreach (var m in list.Traverse()) Console.WriteLine(m);
            else Console.WriteLine("Invalid choice.");
        }

        static void ModuleProgressSorting(List<Progress> progresses)
        {
            Console.WriteLine("--- Progress Sorting (Bubble Sort Only) ---");
            var copy = progresses.ToList();

            Console.WriteLine("Sort by:\n1) Member ID\n2) Progress Value");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
     
                ProgressSorter.BubbleSort(copy, p => p.MemberId);
                Console.WriteLine("\nSorted by Member ID:");
            }
            else if (choice == "2")
            {
  
                ProgressSorter.BubbleSort(copy, p => p.Value);
                Console.WriteLine("\nSorted by Value:");
            }

            foreach (var p in copy) Console.WriteLine(p);
        }

        static void ModuleWorkoutPlan(WorkoutPlan plan)
        {
            Console.WriteLine("--- Workout Plan ---");
            Console.WriteLine("a) Add\nb) Remove\nc) Undo\nd) Redo\ne) View");
            var c = Console.ReadLine();
            if (c == "a") { Console.Write("Exercise: "); plan.AddExercise(Console.ReadLine()); Console.WriteLine("Added."); }
            else if (c == "b") { Console.Write("Exercise: "); Console.WriteLine(plan.RemoveExercise(Console.ReadLine()) ? "Removed." : "Not in plan."); }
            else if (c == "c") Console.WriteLine(plan.Undo() ? "Undo done" : "Nothing to undo");
            else if (c == "d") Console.WriteLine(plan.Redo() ? "Redo done" : "Nothing to redo");
            else if (c == "e") foreach (var ex in plan.ViewPlan()) Console.WriteLine(ex);
            else Console.WriteLine("Invalid choice.");
        }
    }
}
