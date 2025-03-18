using System;

namespace RadiationProtectionBeta_v0._1
{
    /// Klasa konwertująca jednostki związane z promieniowaniem.
    public static class UnitConverter
    {
        /// Konwertuje dawkę pochłoniętą z Gy na rad.
        /// 1 Gy = 100 rad
        public static double GrayToRad(double gray)
        {
            return gray * 100;
        }

        /// Konwertuje dawkę pochłoniętą z rad na Gy.
        /// 1 rad = 0.01 Gy
        public static double RadToGray(double rad)
        {
            return rad * 0.01;
        }

        /// Konwertuje równoważnik dawki z Sv na rem.
        /// 1 Sv = 100 rem
        public static double SievertToRem(double sievert)
        {
            return sievert * 100;
        }

        /// Konwertuje równoważnik dawki z rem na Sv.
        /// 1 rem = 0.01 Sv
        public static double RemToSievert(double rem)
        {
            return rem * 0.01;
        }

        /// Konwertuje ekspozycję z C/kg na R (Rentgen).
        /// 1 C/kg ≈ 3876 R
        public static double CkgToR(double ckg)
        {
            return ckg * 3876;
        }

        /// Konwertuje ekspozycję z R (Rentgen) na C/kg.
        /// 1 R ≈ 0.000258 C/kg
        public static double RToCkg(double r)
        {
            return r * 0.000258;
        }
    }
}
