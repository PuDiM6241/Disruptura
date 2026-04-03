using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Models {
    internal class Coin {
        private int pin;
        private int gold;
        private int silver;
        private int bronze;
        private int copper;
        public int Pin { 
            get { 
                return pin; 
            } 
            set {
                pin = value;
            }
        }
        public int Gold {
            get {
                return gold;
            }
            set {
                if (value < 0) {
                    Pin--;
                    value += Constants.CurrencyStandard.PinToGold;
                }
                else if (value > Constants.CurrencyStandard.PinToGold) {
                    Pin += value / Constants.CurrencyStandard.PinToGold;
                    value %= Constants.CurrencyStandard.PinToGold;
                }
                gold = value;
            }
        }
        public int Silver {
            get {
                return silver;
            }
            set {
                if (value < 0) {
                    Gold--;
                    value += Constants.CurrencyStandard.GoldToSilver;
                } else if (value > Constants.CurrencyStandard.GoldToSilver) {
                    Gold += value / Constants.CurrencyStandard.GoldToSilver;
                    value %= Constants.CurrencyStandard.GoldToSilver;
                }
                silver = value;
            }
        }
        public int Bronze {
            get {
                return bronze;
            }
            set {
                if (value < 0) {
                    Silver--;
                    value += Constants.CurrencyStandard.SilverToBronze;
                } else if (value > Constants.CurrencyStandard.SilverToBronze) {
                    Silver += value / Constants.CurrencyStandard.SilverToBronze;
                    value %= Constants.CurrencyStandard.SilverToBronze;
                }
                bronze = value;
            }
        }
        public int Copper {
            get {
                return copper;
            }
            set {
                if (value < 0) {
                    Bronze--;
                    value += Constants.CurrencyStandard.BronzeToCopper;
                } else if (value > Constants.CurrencyStandard.BronzeToCopper) {
                    Bronze += value / Constants.CurrencyStandard.BronzeToCopper;
                    value %= Constants.CurrencyStandard.BronzeToCopper;
                }
                copper = value;
            }
        }

        public Coin() { }
        public Coin(Coin coin) {
            pin = coin.Pin;
            gold = coin.Gold;
            silver = coin.Silver;
            bronze = coin.Bronze;
            copper = coin.copper;
        }
        public Coin(int pin, int gold, int silver, int bronze, int copper) {
            Pin = pin;
            Gold = gold;
            Silver = silver;
            Bronze = bronze;
            Copper = copper;
        }

        public static Coin operator +(Coin a, Coin b) {
            return new Coin(a.Pin+b.Pin, a.Gold + b.Gold, a.Silver + b.Silver, a.Bronze + b.Bronze, a.Copper + b.Copper);
        }
        public static Coin operator -(Coin a, Coin b) {
            return new Coin(a.Pin - b.Pin, a.Gold - b.Gold, a.Silver - b.Silver, a.Bronze - b.Bronze, a.Copper - b.Copper);
        }
        public bool CanBuy( Coin coin ) {
            Coin testCoin = new Coin(this);
            testCoin -= coin;
            if (testCoin.Pin < 0) return false;
            if (testCoin.Gold < 0) return false;
            if (testCoin.Silver < 0) return false;
            if (testCoin.Bronze < 0) return false;
            if (testCoin.Copper < 0) return false;
            return true;
        }
        
    }
}
