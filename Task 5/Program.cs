ElectronicsStore store = new ElectronicsStore();

Laptop l = new Laptop("Dell", 80000);
Smartphone s = new Smartphone("Samsung", 60000);

store.AddDevice(l);
store.AddDevice(s);

store.ShowAllDeviceDetails();
