#include "kernel.h"
#include "libc.h"
#include "module.h"

// One-shot capability report. No launches, patches, credentials or persistent service.
int _main(void) {
    initKernel();
    initLibc();
    if (!fopen || !fprintf || !fclose || !sceKernelLoadStartModule) return 1;
    FILE *report = fopen("/data/epic-port-remote-probe.log", "w");
    if (!report) return 2;
    fprintf(report, "EPIC_REMOTE_PROBE schema=1\n");
    if (sceKernelGetSystemSwVersion) {
        SceFwInfo version = {0};
        version.unk1 = sizeof(version);
        int result = sceKernelGetSystemSwVersion(&version);
        fprintf(report, "version_result=%08x version=%08x\n", result, version.version);
    }
    int service = sceKernelLoadStartModule("/system/common/lib/libSceSystemService.sprx", 0, 0, 0, 0, 0);
    fprintf(report, "system_service=%08x\n", service);
    if (service >= 0) {
        const char *names[] = {"sceLncUtilInitialize", "sceLncUtilLaunchApp", "sceSystemServiceLaunchApp", "sceSystemServiceGetAppIdOfBigApp"};
        for (unsigned i = 0; i < sizeof(names)/sizeof(names[0]); i++) {
            void *function = 0;
            int result = getFunctionAddressByName(service, (char *)names[i], &function);
            fprintf(report, "%s resolved=%d status=%08x\n", names[i], function != 0, result);
        }
    }
    fprintf(report, "complete=1\n");
    fclose(report);
    return 0;
}
