import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MusteriList } from './musteri-list';

describe('MusteriList', () => {
  let component: MusteriList;
  let fixture: ComponentFixture<MusteriList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MusteriList],
    }).compileComponents();

    fixture = TestBed.createComponent(MusteriList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
