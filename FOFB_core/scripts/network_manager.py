import argparse
import subprocess

#py network_manager.py -m 1 -s Sabat
#py network_manager.py -m 2 -ol Wi-Fi -nl "Ethernet 3"

def switch_wifi_ssid(ssid, new_link):
    # Wywołanie systemowego przełączenia sieci Wi-Fi
    cmd = ["netsh", "wlan", "connect", f"name={ssid}", f"interface={new_link}"]
    subprocess.run(cmd, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)

def switch_interfaces(old_link, new_link):
    cmd = [
        "powershell",
        "-Command",
        f'Set-NetRoute -DestinationPrefix "0.0.0.0/0" -InterfaceAlias "{new_link}" -RouteMetric 1; '
        f'Set-NetRoute -DestinationPrefix "0.0.0.0/0" -InterfaceAlias "{old_link}" -RouteMetric 250; '
        f'Set-NetIPInterface -InterfaceAlias "{new_link}" -AddressFamily IPv4 -InterfaceMetric 1; '
        f'Set-NetIPInterface -InterfaceAlias "{old_link}" -AddressFamily IPv4 -InterfaceMetric 250',
    ]
    subprocess.run(cmd, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)




if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("-m", "--mode", type=int, required=True) #1 - switch wifi ssid, 2 - switch interface
    parser.add_argument("-s", "--ssid", type=str)
    parser.add_argument("-ol", "--old_link", type=str)
    parser.add_argument("-nl", "--new_link", type=str)
    args = parser.parse_args()

    if(args.mode == 1):
        switch_wifi_ssid(args.ssid, args.new_link)
    elif(args.mode == 2):
        switch_interfaces(args.old_link, args.new_link)
    else:
        print("Invalid mode")
        exit()

