import argparse
import subprocess
import re


def get_ipv4_by_interface_name(interface_name):
    try:
        # netsh
        result = subprocess.run(
            ['netsh', 'interface', 'ipv4', 'show', 'addresses', interface_name],
            capture_output=True,
            text=True,
            encoding='cp852'  # polish encoding
        )

        #cannot find netcard
        if result.returncode != 0:
            return None

        # looking for ip
        match = re.search(r'(?:Adres IP|IP Address)\s*:\s*([0-9.]+)', result.stdout)

        if match:
            return match.group(1)  # first group is full ipv4
        return None

    except Exception:
        return None


if __name__ == "__main__":

    parser = argparse.ArgumentParser()
    parser.add_argument("-n", "--ifname", type=str, required=True)
    args = parser.parse_args()
    ifname = args.ifname
    ip = get_ipv4_by_interface_name(ifname)

    if ip:
        print(f"{ip}")
