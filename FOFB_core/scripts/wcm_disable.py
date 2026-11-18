import subprocess


if __name__ == "__main__":
    cmd = [
        "powershell",
        "-Command",
        f'New-ItemProperty -Path "HKLM:\SOFTWARE\Policies\Microsoft\Windows\WcmSvc\Local" -Name "fMinimizeConnections" -Value 0 -PropertyType DWORD -Force'
    ]
    subprocess.run(cmd)


