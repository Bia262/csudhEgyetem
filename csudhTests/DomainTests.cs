using Microsoft.VisualStudio.TestTools.UnitTesting;
using csudh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace csudh.Tests
{
    [TestClass()]
    public class DomainTests
    {
        [TestMethod()]
        public void DomelynTest1()
        {
            Domain domain = new Domain { DomainName= "www.ginaug.com", IpAddress= "155.135.55.123" };
            string elvart = "nincs";
            string kapott = domain.Domelyn(4);
            Assert.AreEqual(elvart,kapott);
        }

        [TestMethod()]
        public void DomelynTest2()
        {
            Domain domain = new Domain { DomainName = "dhvx.csudh.edu", IpAddress = "155.135.1.2" };
            string elvart = "nincs";
            string kapott = domain.Domelyn(3);
            Assert.AreNotEqual(elvart, kapott);
        }
        [TestMethod()]
        public void DomelynTest3()
        {
            Domain domain = new Domain { DomainName = "forfun.com", IpAddress = "100.165.120.54" };
            string elvart = "nincs";
            string kapott = domain.Domelyn(5);
            Assert.AreEqual(elvart, kapott);
        }

        [TestMethod()]
        public void DomelynTest4()
        {
            Domain domain = new Domain { DomainName = "toro6.csudh.edu", IpAddress = "155.135.55.4" };
            string elvart = "nincs";
            string kapott = domain.Domelyn(2);
            Assert.AreNotEqual(elvart, kapott);
        }

        [TestMethod()]
        public void DomelynTest5()
        {
            Domain domain = new Domain { DomainName = "example.org", IpAddress = "194.5.85.88" };
            string elvart = "nincs";
            string kapott = domain.Domelyn(1);
            Assert.AreEqual(elvart, kapott);
        }

        [TestMethod()]
        public void DomelynTest6()
        {
            Domain domain = new Domain { DomainName = "inferno.csudh.edu", IpAddress = "155.135.1.121" };
            string elvart = "nincs";
            string kapott = domain.Domelyn(0);
            Assert.AreNotEqual(elvart, kapott);
        }
    }
}