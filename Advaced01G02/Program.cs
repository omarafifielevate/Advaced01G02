using Advaced01G02.Classes;
using Advaced01G02.Data;
using Advaced01G02.Zoo;

namespace Advaced01G02;

internal class Program
{
    static void Main(string[] args)
    {
        #region Intro

        //Box<int> box = new Box<int>(5);
        //Console.WriteLine(box);

        //Box<string> box1 = new Box<string>("Amr");
        //Console.WriteLine(box1);

        //MyStack<int> myStack1 = new MyStack<int>(5);
        //myStack1.Push(1);
        //myStack1.Push(2);
        //myStack1.Push(3);
        //Console.WriteLine(myStack1.Top()); //3

        //myStack1.Pop();
        //Console.WriteLine(myStack1.Top());//2

        //MyStack<string> myStack2 = new MyStack<string>(5);
        //myStack2.Push("5");
        //myStack2.Push("Ahmed");
        //myStack2.Push("Ali");
        //Console.WriteLine(myStack2.Top()); //Ali

        //myStack2.Pop();
        //Console.WriteLine(myStack2.Top());//Ahmed

        //Pair<int, double> pair1 = new Pair<int, double>(25, 10000);
        //Console.WriteLine(pair1);

        //Pair<string, Pair<int, double>> pair2 = new Pair<string, Pair<int, double>>("Amr", pair1);
        //Console.WriteLine(pair2);

        #endregion

        #region Generic Method

        //double x = 6.25; 
        //double y = 7.23;
        //Utility.Swap(ref x,ref y);
        //Console.WriteLine(x);

        //Utility.PrintArr(new int[] { 1, 2, 3 });


        //Utility.PrintArr(new string[] { "Mohamed", "Ali", "Amr" });


        //Console.WriteLine(Utility.FindMax(new int[] { 1, 2, 3, 80, 20 }));


        #endregion

        #region Generic Interface

        //ProductRepository productRepository = new ProductRepository();
        //productRepository.Add(new Product(10, "Laptop", 100000));
        //productRepository.Add(new Product(11, "Phone", 50000));

        //Console.WriteLine(productRepository.GetById(10));
        //Console.WriteLine("__________________________________________");

        //foreach(Product product in productRepository.GetAll())
        //{
        //    Console.WriteLine(product);
        //}


        #endregion

        #region Constrains

        //Container<int> container = new Container<int>(5);
        //Console.WriteLine(container);
        //Container<double> container1 = new Container<double>(5);
        //Console.WriteLine(container1);

        //Container<string> container2 = new Container<string>("Amr");
        //Console.WriteLine(container2);

        //Container<Product> container2 = new Container<Product>(new Product(10, "Laptop", 100000));
        //Console.WriteLine(container2);

        //AminalShelter shelter = new AminalShelter();


        #endregion

        #region Invariance & Convariance & Contravariance

        //List<Cat> cats = new List<Cat>();
        //List<Animal> animals = cats; //Unsafe (Invalid) => Invariance

        //List<Cat> cats = new List<Cat>();
        //IEnumerable<Animal> animals = cats; //safe (Read Only) => Convariance (out T)

        //List<Animal> animals = new List<Animal>();
        //List<Cat> cats = animals; //safe (wirte Only) => Contravariance (In T)

        //IShelter<Cat> catShelter = new CatShelter();
        //IShelter<Animal> animalShelter = catShelter; //safe (Read Only) => Convariance (out T) Parent => Child

        //IShelter<Animal> animalShelter = new AnimalShelter();
        //IShelter<Cat> catShelter = animalShelter; //safe (wirte Only) => Contravariance (In T)



        #endregion

        #region Static

        //Box<int> box = new Box<int>(10);
        //Box<int>.Counter += 10;
        //Console.WriteLine(Box<int>.Counter);//10

        //Box<string> box1 = new Box<string>("Amr");
        //Box<string>.Counter += 20;
        //Console.WriteLine(Box<string>.Counter);//20

        //Box<int> box2 = new Box<int>(10);
        //Box<int>.Counter += 10;
        //Console.WriteLine(Box<int>.Counter);//20

        #endregion




    }
}
