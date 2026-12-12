import { Routes } from '@angular/router';
import { Login } from './features/auth/pages/login/login';
import { DashboardHome } from './features/dashboard/pages/dashboard-home/dashboard-home';
import { authGuard } from './core/guards/auth-guard';
import { customerRequiredGuard } from './core/guards/customer-required.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'login',
  },
  {
    path: 'login',
    component: Login,
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    component: DashboardHome,
    children: [
      {
        path: 'musteri/yeni',
        loadComponent: () =>
          import('./features/musteri/pages/musteri-create/musteri-create').then(
            (m) => m.MusteriCreate,
          ),
      },
      {
        path: 'musteri/detay',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/musteri/pages/musteri-list/musteri-detail').then(
            (m) => m.MusteriDetail,
          ),
      },
      {
        path: 'hesap/ac',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/hesap/pages/hesap-create/hesap-create').then((m) => m.HesapCreate),
      },
      {
        path: 'hesap/liste',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/hesap/pages/hesap-list/hesap-list').then((m) => m.HesapList),
      },
      {
        path: 'hesap/hareket',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/hesap/pages/hesap-hareket/hesap-hareket').then(
            (m) => m.HesapHareket,
          ),
      },
      {
        path: 'transfer/eft-havale',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/transfer/pages/para-transferi/para-transferi').then(
            (m) => m.ParaTransferi,
          ),
      },
      {
        path: 'transfer/gecmis',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/transfer/pages/transfer-gecmisi/transfer-gecmisi').then(
            (m) => m.TransferGecmisi,
          ),
      },
      {
        path: 'hesap/islem',
        pathMatch: 'full',
        redirectTo: 'hesap/islem/yatir',
      },
      {
        path: 'hesap/islem/yatir',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/hesap/pages/hesap-islem/hesap-islem').then((m) => m.HesapIslem),
        data: { operationMode: 'yatir' },
      },
      {
        path: 'hesap/islem/cek',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/hesap/pages/hesap-islem/hesap-islem').then((m) => m.HesapIslem),
        data: { operationMode: 'cek' },
      },
      {
        path: 'hesap/virman',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/hesap/pages/virman/virman').then((m) => m.Virman),
      },
      {
        path: 'doviz/al',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/doviz/pages/doviz-islem/doviz-islem').then((m) => m.DovizIslem),
        data: { operationMode: 'al' },
      },
      {
        path: 'doviz/sat',
        canActivate: [customerRequiredGuard],
        loadComponent: () =>
          import('./features/doviz/pages/doviz-islem/doviz-islem').then((m) => m.DovizIslem),
        data: { operationMode: 'sat' },
      },
      {
        path: 'yonetim/subeler',
        loadComponent: () =>
          import('./features/yonetim/pages/sube-yonetim/sube-yonetim').then((m) => m.SubeYonetim),
      },
      {
        path: 'yonetim/personel',
        loadComponent: () =>
          import('./features/yonetim/pages/personel-yonetim/personel-yonetim').then(
            (m) => m.PersonelYonetim,
          ),
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'login',
  },
];
