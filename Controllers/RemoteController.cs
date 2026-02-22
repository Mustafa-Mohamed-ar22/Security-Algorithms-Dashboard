using Microsoft.AspNetCore.Mvc;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class RemoteController : Controller
    {
        public IActionResult isCoprime(int KeyA)
        {
            if(Gcd(KeyA,26)==1)
                return Json(true);
            return Json("please Enter Valid A , A must be coprime with 26");
        }
        private int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }


        public IActionResult isValidE(int E,int P,int Q)
        {
            int phay = (P - 1) * (Q - 1);
            if(E<phay&&E>1&&Gcd(E,phay)==1)
                return Json(true);
            return Json(false);
        }

        public IActionResult IsPrimeP(int P)
        {
            if (P <= 1)
                return Json("Must be prime");

            for (int i = 2; i <= Math.Sqrt(P); i++)
            {
                if (P % i == 0)
                    return Json("Must be prime");
            }

            return Json(true);
        }

        public IActionResult IsPrimeQ(int Q)
        {
            if (Q <= 1)
                return Json("Must be prime");

            for (int i = 2; i <= Math.Sqrt(Q); i++)
            {
                if (Q % i == 0)
                    return Json("Must be prime");
            }

            return Json(true);
        }
    }
}