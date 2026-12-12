import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HesapList } from './hesap-list';

describe('HesapList', () => {
  let component: HesapList;
  let fixture: ComponentFixture<HesapList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HesapList],
    }).compileComponents();

    fixture = TestBed.createComponent(HesapList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
